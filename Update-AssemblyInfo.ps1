$PSScriptRoot | Get-ChildItem -Recurse -File -Filter "AssemblyInfo.cs" | ForEach-Object {
	$content = Get-Content $_.FullName -Raw -Encoding UTF8
	if ($null -eq $content) { return }
	$content = [regex]::Replace($content, "\d{4}", (Get-Date).ToString("yyyy"))
	$content = [regex]::Replace($content, "\d{1,4}\.\d{1,2}\.\d{1,2}\.\d{1,4}", (Get-Date).ToString("yyyy.MM.dd.HHmm"))
	$content | Out-File $_.FullName -Force -Encoding UTF8 -NoNewLine
}