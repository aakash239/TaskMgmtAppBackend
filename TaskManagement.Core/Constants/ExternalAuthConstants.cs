namespace TaskManagement.Core.Constants;

public static class ExternalAuthConstants
{
    public const int NonceLifetimeMinutes = 5;
    //Successful consumption invalidates the nonce immediately, even before five minutes have passed.
    //If someone takes longer than five minutes to complete Google authentication, they will need to initiate a new attempt.
    public const int NonceSizeInBytes = 32;

    public const int BrowserBindingSizeInBytes = 32;
    //another independent random value to associate the authentication attempt with the browser that initiated it.
    //possession of a Google ID token alone should not be sufficient to replay an authentication attempt from another browser.
}