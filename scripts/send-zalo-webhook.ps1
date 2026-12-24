<#
.SYNOPSIS
Sends a signed Zalo webhook to a chat-service, so the flow can be tried without a real Official Account.

.EXAMPLE
./send-zalo-webhook.ps1 -Url http://localhost:5006/webhooks/zalo/acme -AppId app-1 -SecretKey secret -OaId oa-1 -Text "Xin chao"

.EXAMPLE
./send-zalo-webhook.ps1 -Url ... -AppId app-1 -SecretKey secret -OaId oa-1 -Event user_send_image
Events that NovaCore does not handle answer 200 and are only logged.

.EXAMPLE
./send-zalo-webhook.ps1 -Url ... -AppId app-1 -SecretKey secret -OaId oa-1 -BadSignature
Answers 401.
#>
param(
    [Parameter(Mandatory = $true)][string]$Url,
    [Parameter(Mandatory = $true)][string]$AppId,
    [Parameter(Mandatory = $true)][string]$SecretKey,
    [Parameter(Mandatory = $true)][string]$OaId,
    [string]$UserId = "sim-user-1",
    [string]$UserName = "",
    [string]$Text = "Xin chao tu may gia lap",
    [string]$MessageId = "",
    [string]$Event = "user_send_text",
    [switch]$BadSignature
)

if ([string]::IsNullOrWhiteSpace($MessageId)) {
    $MessageId = "sim-" + [guid]::NewGuid().ToString("N")
}

$timestamp = [string][DateTimeOffset]::UtcNow.ToUnixTimeMilliseconds()
$sender = @{ id = $UserId }
if ($UserName) { $sender.display_name = $UserName }

$payload = [ordered]@{
    app_id = $AppId
    sender = $sender
    user_id_by_app = "sim-by-app"
    recipient = @{ id = $OaId }
    event_name = $Event
    message = @{ text = $Text; msg_id = $MessageId }
    timestamp = $timestamp
}
$body = $payload | ConvertTo-Json -Depth 5 -Compress

$signedText = if ($BadSignature) { "forged" } else { "$AppId$body$timestamp$SecretKey" }
$sha = [System.Security.Cryptography.SHA256]::Create()
$bytes = [System.Text.Encoding]::UTF8.GetBytes($signedText)
$hash = ($sha.ComputeHash($bytes) | ForEach-Object { $_.ToString("x2") }) -join ""

Write-Host "POST $Url"
Write-Host "Body: $body"
try {
    $response = Invoke-WebRequest `
        -Uri $Url `
        -Method Post `
        -ContentType "application/json; charset=utf-8" `
        -Headers @{ "X-ZEvent-Signature" = "mac=$hash" } `
        -Body ([System.Text.Encoding]::UTF8.GetBytes($body)) `
        -UseBasicParsing
    Write-Host "Status: $($response.StatusCode)"
} catch {
    $status = $_.Exception.Response.StatusCode.value__
    Write-Host "Status: $status"
}
