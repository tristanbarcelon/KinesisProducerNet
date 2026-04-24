using Amazon.Runtime;
using Amazon.Runtime.Credentials;

namespace KinesisProducerNet
{
    internal class DefaultAWSCredentialsProviderChain : AWSCredentials
    {
        public override ImmutableCredentials GetCredentials()
        {
            return DefaultAWSCredentialsIdentityResolver.GetCredentials(null).GetCredentials();
        }
    }
}