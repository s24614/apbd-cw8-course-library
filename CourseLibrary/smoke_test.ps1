Add-Type -AssemblyName System.Web
Add-Type -AssemblyName System.Net.Http

$base = "http://localhost:5399"
$handler = New-Object System.Net.Http.HttpClientHandler
$handler.CookieContainer = New-Object System.Net.CookieContainer
$client = New-Object System.Net.Http.HttpClient($handler)

function Decode([string]$s) { return [System.Net.WebUtility]::HtmlDecode($s) }

function Get-Page([string]$url) {
    $resp = $client.GetAsync($url).Result
    return @{ Html = Decode($resp.Content.ReadAsStringAsync().Result); Status = [int]$resp.StatusCode }
}

function Get-FormToken([string]$url) {
    $p = Get-Page $url
    $m = ([regex]'<input name="__RequestVerificationToken"[^>]*value="([^"]*)"').Matches($p.Html)
    $token = $null
    if ($m.Count -gt 0) { $token = $m[0].Groups[1].Value }
    return @{ Html = $p.Html; Token = $token; Status = $p.Status }
}

function New-FormPost([string]$url, [string]$token, $fields) {
    $pairs = @()
    foreach ($k in $fields.Keys) {
        $pairs += [System.Web.HttpUtility]::UrlEncode($k) + "=" + [System.Web.HttpUtility]::UrlEncode([string]$fields[$k])
    }
    $pairs += "__RequestVerificationToken=" + [System.Web.HttpUtility]::UrlEncode($token)
    $content = New-Object System.Net.Http.StringContent(($pairs -join "&"), [System.Text.Encoding]::UTF8, "application/x-www-form-urlencoded")
    $resp = $client.PostAsync($url, $content).Result
    return @{ Html = Decode($resp.Content.ReadAsStringAsync().Result); Status = [int]$resp.StatusCode }
}

# 1) GET /Books
$p = Get-Page "$base/Books"
"1) GET /Books -> $($p.Status) | author Szczepanski: $($p.Html -match 'Szczepa') | seed book: $($p.Html -match 'Kamienie na szaniec') | ISBN col: $($p.Html -match '978-83-07-03105-7') | at least 5 rows: $(($p.Html -split '<tr>').Count - 2 -ge 5)"

# 2) GET /Authors
$p = Get-Page "$base/Authors"
"2) GET /Authors -> $($p.Status) | Reymont: $($p.Html -match 'Reymont') | Sienkiewicz: $($p.Html -match 'Sienkiewicz') | books col: $($p.Html -match 'W pustyni i w puszczy')"

# 3) GET /Books/Create (token + author select)
$f = Get-FormToken "$base/Books/Create"
"3) GET /Books/Create -> $($f.Status) | token: $([bool]$f.Token) | author option: $($f.Html -match 'Szczepa') | has form: $($f.Html -match '<form')"

# 4) GET /Borrowings/Create (book select)
$f4 = Get-FormToken "$base/Borrowings/Create"
"4) GET /Borrowings/Create -> $($f4.Status) | token: $([bool]$f4.Token) | book option Chlop: $($f4.Html -match 'Ch.opie')"

# 5) POST /Books/Create - VALID
$r5 = New-FormPost "$base/Books/Create" $f.Token ([ordered]@{ Title = "Smoke Test Book"; Isbn = "978-99-999-0000-1"; PublishedYear = "2023"; AuthorId = "1" })
"5) POST /Books/Create valid -> $($r5.Status) | new book on list: $($r5.Html -match 'Smoke Test Book')"

# 6a) POST /Books/Create - INVALID form (empty title/isbn, year 1850)
$f6a = Get-FormToken "$base/Books/Create"
$r6a = New-FormPost "$base/Books/Create" $f6a.Token ([ordered]@{ Title = ""; Isbn = ""; PublishedYear = "1850"; AuthorId = "1" })
"6a) POST invalid form -> $($r6a.Status) | err title: $($r6a.Html -match 'Tyt.. jest wymagany') | err year: $($r6a.Html -match 'w..kszy ni. 1900') | err isbn: $($r6a.Html -match 'ISBN jest wymagane')"

# 6b) POST /Books/Create - form valid, but nonexistent author (business rule)
$f6b = Get-FormToken "$base/Books/Create"
$r6b = New-FormPost "$base/Books/Create" $f6b.Token ([ordered]@{ Title = "Ghost Author Book"; Isbn = "978-99-999-0000-2"; PublishedYear = "2000"; AuthorId = "999" })
"6b) POST nonexistent author -> $($r6b.Status) | business error: $($r6b.Html -match 'autor nie istnieje')"

# 7) POST /Borrowings/Create - VALID (book 1)
$f7 = Get-FormToken "$base/Borrowings/Create"
$r7 = New-FormPost "$base/Borrowings/Create" $f7.Token ([ordered]@{ BookId = "1"; BorrowerName = "Smoke Tester" })
"7) POST /Borrowings/Create valid -> $($r7.Status) | redirected to books list: $($r7.Html -match 'Ksi..ki w bibliotece')"

# 8) GET /Books/Details/1 - new borrower in history
$p8 = Get-Page "$base/Books/Details/1"
"8) GET /Books/Details/1 -> $($p8.Status) | borrower Smoke Tester: $($p8.Html -match 'Smoke Tester') | history section: $($p8.Html -match 'Historia wypo')"

# 9) POST /Borrowings/Create - INVALID (nonexistent book 42, business rule)
$f9 = Get-FormToken "$base/Borrowings/Create"
$r9 = New-FormPost "$base/Borrowings/Create" $f9.Token ([ordered]@{ BookId = "42"; BorrowerName = "Ghost" })
"9) POST /Borrowings/Create bad book -> $($r9.Status) | business rule error: $($r9.Html -match 'ksi..ka nie istnieje w bibliotece')"

# 10) GET /Books/Details/999 - NotFound
$p10 = Get-Page "$base/Books/Details/999"
"10) GET /Books/Details/999 -> $($p10.Status) (expected 404)"
