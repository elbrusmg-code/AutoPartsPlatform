# Cloudflare R2 Storage

Use these settings when switching uploads from local disk storage to Cloudflare R2.

```txt
FileStorage__Provider=R2
FileStorage__S3__ServiceUrl=https://<ACCOUNT_ID>.r2.cloudflarestorage.com
FileStorage__S3__BucketName=<BUCKET_NAME>
FileStorage__S3__AccessKey=<ACCESS_KEY_ID>
FileStorage__S3__SecretKey=<SECRET_ACCESS_KEY>
FileStorage__S3__PublicBaseUrl=https://<PUBLIC_R2_DOMAIN_OR_CUSTOM_DOMAIN>
FileStorage__S3__Region=auto
FileStorage__S3__ForcePathStyle=true
```

Never commit real AccessKey or SecretKey.
Use environment variables on Render/Railway/Azure, or appsettings.Development.json/user-secrets locally.

For local development, `AutoParts.Api/appsettings.Development.json` can contain real R2 credentials only if it is ignored and untracked by Git. Never commit it.

`FileStorage__Provider=S3` uses the same S3-compatible provider. Unknown or missing provider values fall back to local storage.

## Troubleshooting

If R2 upload succeeds but the returned URL does not open in a browser:

- `FileStorage__S3__PublicBaseUrl` is missing or points to the wrong domain.
- Bucket public access, the public development URL, or the custom domain is not enabled in Cloudflare.
- The object exists in the bucket, but the browser URL is private.

If upload fails before reaching R2, check the API logs for missing configuration field names. Logs must not include access keys or secret keys.
