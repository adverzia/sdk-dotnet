namespace Adverzia.Sdk.Exceptions
{
    /// <summary>The X-Adverzia-Signature header did not match the webhook payload.</summary>
    public sealed class AdverziaWebhookSignatureException : AdverziaException
    {
        public AdverziaWebhookSignatureException()
            : base("Webhook signature verification failed.") { }
    }
}
