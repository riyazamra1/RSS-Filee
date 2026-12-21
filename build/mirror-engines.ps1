<#
.SYNOPSIS
  Placeholder for a future RSS-owned engine mirror publisher.

.DESCRIPTION
  The upstream Filee Cloudflare R2 publisher has been removed. RSS Project does not publish to or depend on the
  upstream owner's storage account. Do not add an endpoint or credentials here until RSS has its own configured
  Cloudflare R2 bucket, access policy, domain and release process.
#>
$ErrorActionPreference = 'Stop'
throw 'The inherited upstream mirror publisher is disabled. Configure an RSS-owned engine mirror before publishing.'
