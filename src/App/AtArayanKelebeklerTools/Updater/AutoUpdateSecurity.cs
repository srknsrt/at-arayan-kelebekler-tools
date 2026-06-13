namespace AtArayanKelebeklerTools.Updater;

internal static class AutoUpdateSecurity
{
    public static bool IsSignatureVerificationRequired => false;

    public static bool TryGetAuthenticodePublisherThumbprint(out string thumbprint)
    {
        thumbprint = string.Empty;
        return false;
    }

    public static bool TryGetEd25519PublicKey(out string publicKey)
    {
        publicKey = string.Empty;
        return false;
    }
}