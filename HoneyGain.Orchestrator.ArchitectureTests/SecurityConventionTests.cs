using System;
using System.IO;
using System.Linq;
using System.Text.Json;

using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace HoneyGain.Orchestrator.ArchitectureTests
{
    [TestFixture]
    public sealed class SecurityConventionTests
    {
        [Test]
        public void ProductionCodeShouldNotHardcodeIpAddresses() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => IsHardcodedIpAddress(line),
                "Read IP addresses from configuration."),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotHardcodeConnectionStrings() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("Server=", StringComparison.OrdinalIgnoreCase) ||
                    line.Contains("Data Source=", StringComparison.OrdinalIgnoreCase),
                "Read connection strings from configuration."),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotUseWeakHashFunctions() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<IdentifierNameSyntax>()
                .Where(identifier => identifier.Identifier.ValueText is "MD5" or "SHA1" or "SHA256" &&
                    identifier.Identifier.ValueText is "MD5" or "SHA1")
                .Select(identifier => ArchitectureTestHelpers.Describe(identifier, "Use SHA-256 or above.")),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotUseDesOrRc4() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<IdentifierNameSyntax>()
                .Where(identifier => identifier.Identifier.ValueText is "DES" or "TripleDES" or "RC2" or "RC4")
                .Select(identifier => ArchitectureTestHelpers.Describe(identifier, "Use AES.")),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotDisableCertificateValidation() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("DangerousAcceptAnyServerCertificateValidator", StringComparison.Ordinal) ||
                    line.Contains("ServerCertificateCustomValidationCallback", StringComparison.Ordinal),
                "Never deactivate server certificate validation."),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotUseClearTextProtocols() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("\"http://", StringComparison.Ordinal),
                "Use encrypted protocols; exempt loopback."),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotAllowAnyOrigin() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("AllowAnyOrigin", StringComparison.Ordinal),
                "Enumerate specific authorised origins."),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotDisableRequestSizeLimits() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("DisableRequestSizeLimit", StringComparison.Ordinal) ||
                    line.Contains("RequestSizeLimit", StringComparison.Ordinal),
                "Do not deactivate or excessively raise request body limits."),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotUseBinaryFormatter() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<IdentifierNameSyntax>()
                .Where(identifier => identifier.Identifier.ValueText is
                    "BinaryFormatter" or "NetDataContractSerializer" or "SoapFormatter" or
                    "LosFormatter" or "ObjectStateFormatter")
                .Select(identifier => ArchitectureTestHelpers.Describe(identifier, "Never use insecure deserialisers.")),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotUseProcessStartWithUserData() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<InvocationExpressionSyntax>()
                .Where(invocation => invocation.Expression.ToString().Contains("Process.Start", StringComparison.Ordinal))
                .Select(invocation => ArchitectureTestHelpers.Describe(invocation, "Never pass user-controlled data to OS commands.")),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotComposeSqlByConcatenation() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("SELECT ", StringComparison.OrdinalIgnoreCase) &&
                    line.Contains("+", StringComparison.Ordinal),
                "Use parameterised queries."),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotConstructRegexFromUserData() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<ObjectCreationExpressionSyntax>()
                .Select(creation => ArchitectureTestHelpers.Describe(creation, "Escape user data and specify a timeout."))
                .Where(message => message.Contains("Regex", StringComparison.Ordinal)),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotUseTypeNameHandling() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("TypeNameHandling", StringComparison.Ordinal),
                "Never use TypeNameHandling other than None."),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotUseUnsafeInlineOrEval() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("unsafe-inline", StringComparison.Ordinal) ||
                    line.Contains("unsafe-eval", StringComparison.Ordinal),
                "Configure restrictive Content Security Policies."),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotRedirectToUserUrls() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<InvocationExpressionSyntax>()
                .Where(invocation => invocation.Expression.ToString() is "Redirect" or "Controller.Redirect")
                .Select(invocation => ArchitectureTestHelpers.Describe(invocation, "Use LocalRedirect or IsLocalUrl.")),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotEmitRawHtml() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("Html.Raw", StringComparison.Ordinal),
                "Encode user-controlled data for its output context."),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotSetCookiesWithoutSecureFlag() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<ObjectCreationExpressionSyntax>()
                .Where(creation => creation.Type.ToString() is "CookieOptions" or "System.Net.Http.CookieOptions")
                .Select(creation => ArchitectureTestHelpers.Describe(creation, "Set Secure on every cookie.")),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotIgnoreAntiforgery() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("IgnoreAntiforgeryToken", StringComparison.Ordinal),
                "Validate antiforgery tokens on state-changing endpoints."),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotUseHttpClientDirectly() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<ObjectCreationExpressionSyntax>()
                .Where(creation => creation.Type.ToString() is "HttpClient" or "System.Net.Http.HttpClient")
                .Select(creation => ArchitectureTestHelpers.Describe(creation, "Use NuciWeb.HTTP HttpClientCreator.")),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotBindIpAddressAny() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("IPAddress.Any", StringComparison.Ordinal),
                "Bind IPv6Any for listeners that accept IPv6."),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotLogSecretsViaMessageText() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("logger", StringComparison.OrdinalIgnoreCase) &&
                    (line.Contains("Password", StringComparison.Ordinal) ||
                    line.Contains("ApiKey", StringComparison.Ordinal) ||
                    line.Contains("Secret", StringComparison.Ordinal)),
                "Never place secrets in log messages."),
            Is.Empty);

        [Test]
        public void AppSettingsShouldNotContainPlaintextSecrets() => Assert.That(
            FindPlaintextSecretViolations(Path.Combine(
                ArchitectureTestSources.RootDirectory,
                "HoneyGain.Orchestrator",
                "appsettings.json")),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotGrantEveryoneFilePermissions() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("Everyone", StringComparison.Ordinal) &&
                    line.Contains("FileSystemRights", StringComparison.Ordinal),
                "Apply least-privilege file permissions."),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotUseGetTempFileName() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("GetTempFileName", StringComparison.Ordinal),
                "Use GetRandomFileName with restricted permissions."),
            Is.Empty);

        private static bool IsHardcodedIpAddress(string line)
        {
            string[] parts = line.Split(' ', '"', '\'', '/', ':', ';', ',', '(', ')', '[', ']');

            foreach (string part in parts)
            {
                if (part.Length is < 7 or > 15)
                {
                    continue;
                }

                string[] octets = part.Split('.');

                if (octets.Length is not 4)
                {
                    continue;
                }

                bool allNumeric = true;

                foreach (string octet in octets)
                {
                    if (octet.Length is 0 || octet.Length > 3 || !octet.All(char.IsDigit))
                    {
                        allNumeric = false;
                    }
                }

                if (allNumeric && part is not ("127.0.0.1" or "0.0.0.0" or "255.255.255.255"))
                {
                    return true;
                }
            }

            return false;
        }

        private static System.Collections.Generic.IEnumerable<string> FindPlaintextSecretViolations(string path)
        {
            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));

            foreach (JsonProperty section in document.RootElement.EnumerateObject())
            {
                if (section.Name is not ("securitySettings" or "dataStoreSettings") ||
                    section.Value.ValueKind is not JsonValueKind.Object)
                {
                    continue;
                }

                foreach (JsonProperty key in section.Value.EnumerateObject())
                {
                    if (key.Value.ValueKind is not JsonValueKind.String)
                    {
                        continue;
                    }

                    string? rawValue = key.Value.GetString();
                    string value = rawValue;

                    if (value is null)
                    {
                        value = string.Empty;
                    }

                    if (value.Length > 0 && !value.StartsWith("[[", StringComparison.Ordinal) &&
                        (key.Name.Contains("key", StringComparison.OrdinalIgnoreCase) ||
                        key.Name.Contains("secret", StringComparison.OrdinalIgnoreCase) ||
                        key.Name.Contains("password", StringComparison.OrdinalIgnoreCase)))
                    {
                        yield return $"{path}: {key.Name} must be a placeholder.";
                    }
                }
            }
        }
    }
}
