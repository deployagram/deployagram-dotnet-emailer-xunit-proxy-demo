using Xunit;

namespace Emailer.Tests;

[CollectionDefinition("Emailer")]
public sealed class EmailerCollection : ICollectionFixture<EmailerApplicationFixture>
{
}
