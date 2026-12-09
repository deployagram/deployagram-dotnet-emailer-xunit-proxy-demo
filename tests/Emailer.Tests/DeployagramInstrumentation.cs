using Deployagram.XUnit;
using Xunit;

// Starts Deployagram once for the test run, and posts each test class's proxy settings before its tests.
[assembly: AssemblyFixture(typeof(DeployagramRunFixture))]
[assembly: DeployagramTest]
