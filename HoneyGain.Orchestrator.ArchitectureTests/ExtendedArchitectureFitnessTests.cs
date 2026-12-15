using System;
using System.Linq;
using Assembly = System.Reflection.Assembly;
using Type = System.Type;

using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using ArchUnitNET.Loader;
using ArchUnitNET.NUnit;

using NUnit.Framework;

namespace HoneyGain.Orchestrator.ArchitectureTests
{
    [TestFixture]
    public sealed class ExtendedArchitectureFitnessTests
    {
        private static readonly Assembly[] productionAssemblies = [typeof(Startup).Assembly];

        private static readonly Architecture architecture = new ArchLoader()
            .LoadAssemblies(productionAssemblies)
            .Build();

        [TestCase("HoneyGain.Orchestrator.Api.Requests")]
        [TestCase("HoneyGain.Orchestrator.Api.Responses")]
        [TestCase("HoneyGain.Orchestrator.Configuration")]
        [TestCase("HoneyGain.Orchestrator.Logging")]
        [TestCase("HoneyGain.Orchestrator.Service")]
        public void DocumentedNamespacesShouldContainTypes(string namespaceName)
        {
            Assert.That(
                productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                    .Any(type => type.Namespace is not null &&
                        (Equals(type.Namespace, namespaceName) ||
                        type.Namespace.StartsWith(namespaceName + ".", StringComparison.Ordinal))),
                $"Namespace {namespaceName} must contain types.");

            Types().That().ResideInNamespace(namespaceName)
                .Should().Exist()
                .Check(architecture);
        }

        [TestCase("HoneyGain.Orchestrator.DataAccess.DataObjects", "HoneyGain.Orchestrator.Service")]
        [TestCase("HoneyGain.Orchestrator.DataAccess.DataObjects", "HoneyGain.Orchestrator.Configuration")]
        [TestCase("HoneyGain.Orchestrator.DataAccess.DataObjects", "Microsoft.AspNetCore")]
        [TestCase("HoneyGain.Orchestrator.Service.Models", "HoneyGain.Orchestrator.DataAccess")]
        [TestCase("HoneyGain.Orchestrator.Service.Models", "Microsoft.AspNetCore")]
        [TestCase("HoneyGain.Orchestrator.Service.Models", "NuciDAL")]
        [TestCase("HoneyGain.Orchestrator.Service.Mapping", "HoneyGain.Orchestrator.Api")]
        [TestCase("HoneyGain.Orchestrator.Service.Mapping", "Microsoft.AspNetCore")]
        [TestCase("HoneyGain.Orchestrator.Api.Controllers", "HoneyGain.Orchestrator.DataAccess")]
        [TestCase("HoneyGain.Orchestrator.Api.Controllers", "NuciDAL")]
        [TestCase("HoneyGain.Orchestrator.Api.Controllers", "Microsoft.EntityFrameworkCore")]
        [TestCase("HoneyGain.Orchestrator.Api.Requests", "HoneyGain.Orchestrator.DataAccess")]
        [TestCase("HoneyGain.Orchestrator.Api.Responses", "HoneyGain.Orchestrator.DataAccess")]
        [TestCase("HoneyGain.Orchestrator.Configuration", "HoneyGain.Orchestrator.DataAccess")]
        [TestCase("HoneyGain.Orchestrator.Configuration", "HoneyGain.Orchestrator.Api")]
        [TestCase("HoneyGain.Orchestrator.Logging", "HoneyGain.Orchestrator.DataAccess")]
        [TestCase("HoneyGain.Orchestrator.Logging", "HoneyGain.Orchestrator.Api")]
        public void LayersShouldNotDependOnForbiddenBoundaries(string source, string forbidden)
        {
            Assert.That(
                productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                    .Any(type => type.Namespace is not null &&
                        (Equals(type.Namespace, source) ||
                        type.Namespace.StartsWith(source + ".", StringComparison.Ordinal))),
                $"The source boundary {source} must contain types.");

            Types().That().ResideInNamespace(source)
                .Should().NotDependOnAny(Types().That().ResideInNamespace(forbidden))
                .Check(architecture);
        }

        [Test]
        public void ProductionTypesShouldNotBeInForbiddenNamespaces() => Assert.That(
            productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type => type.Namespace is not null)
                .Where(type => type.Namespace!.Contains(".Interfaces", StringComparison.Ordinal) ||
                    type.Namespace!.Contains(".Enumerations", StringComparison.Ordinal) ||
                    type.Namespace!.Contains(".Enums", StringComparison.Ordinal) ||
                    type.Namespace!.Contains(".Helpers", StringComparison.Ordinal) ||
                    type.Namespace!.Contains(".Utils", StringComparison.Ordinal) ||
                    type.Namespace!.Contains(".Common", StringComparison.Ordinal) ||
                    type.Namespace!.Contains(".Misc", StringComparison.Ordinal))
                .Select(type => type.FullName),
            Is.Empty);

        [Test]
        public void ServicesShouldImplementColocatedInterfaces() => Assert.That(
            productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type => type.Namespace is not null &&
                    type.Namespace.StartsWith("HoneyGain.Orchestrator.Service", StringComparison.Ordinal) &&
                    !type.Namespace.StartsWith("HoneyGain.Orchestrator.Service.Models", StringComparison.Ordinal) &&
                    !type.Namespace.StartsWith("HoneyGain.Orchestrator.Service.Mapping", StringComparison.Ordinal) &&
                    type.IsClass && type.Name.EndsWith("Service", StringComparison.Ordinal))
                .Where(type => !type.IsInterface)
                .Where(type => Equals(type.Namespace, "HoneyGain.Orchestrator.Service"))
                .Where(type => !type.GetInterfaces().Any(candidate =>
                    Equals(candidate.Name, "I" + type.Name) &&
                    Equals(candidate.Namespace, type.Namespace)))
                .Select(type => type.FullName),
            Is.Empty);

        [Test]
        public void ControllersShouldBePublicClassesWithPluralNames() => Assert.That(
            ControllerTypes()
                .Where(type => !type.IsPublic || !type.Name.EndsWith("Controller", StringComparison.Ordinal) ||
                    type.Name.Length <= "Controller".Length ||
                    !char.IsLower(type.Name[type.Name.Length - "Controller".Length - 1]) ||
                    !Equals(type.Name[type.Name.Length - "Controller".Length - 1], 's'))
                .Select(type => type.FullName),
            Is.Empty);

        [Test]
        public void ControllerConstructorsShouldNotTakePersistenceOrHttpContext() => Assert.That(
            ControllerTypes()
                .SelectMany(type => type.GetConstructors())
                .SelectMany(constructor => constructor.GetParameters())
                .Where(parameter =>
                    parameter.ParameterType.Namespace is not null &&
                    (parameter.ParameterType.Namespace.Contains("DataAccess", StringComparison.Ordinal) ||
                    parameter.ParameterType.Namespace.Contains("EntityFrameworkCore", StringComparison.Ordinal) ||
                    Equals(parameter.ParameterType.Name, "HttpContext")))
                .Select(parameter => $"{parameter.Member.DeclaringType!.Name}: {parameter.ParameterType.Name}"),
            Is.Empty);

        [Test]
        public void PublicProductionClassesShouldBeSealedOrStaticOrHostTypes() => Assert.That(
            productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type => type.IsClass && type.IsPublic && !type.IsNested)
                .Where(type => type.Namespace is not null &&
                    type.Namespace.StartsWith("HoneyGain.Orchestrator", StringComparison.Ordinal))
                .Where(type => !type.IsSealed && !type.IsAbstract)
                .Where(type => type.Name is not "Startup" and not "Program")
                .Where(type => !type.Name.EndsWith("Controller", StringComparison.Ordinal))
                .Where(type => !type.Name.EndsWith("Request", StringComparison.Ordinal))
                .Where(type => !type.Name.EndsWith("Response", StringComparison.Ordinal))
                .Where(type => !type.Name.EndsWith("Service", StringComparison.Ordinal))
                .Select(type => type.FullName),
            Is.Empty);

        [Test]
        public void DataObjectsShouldDeriveFromEntityBaseOrBeSealed() => Assert.That(
            productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type => Equals(type.Namespace, "HoneyGain.Orchestrator.DataAccess.DataObjects"))
                .Where(type => !type.IsSealed)
                .Select(type => type.FullName),
            Is.Empty);

        [Test]
        public void EnumsShouldNotUseEnumerationsOrEnumsNamespaces() => Assert.That(
            productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type => type.IsEnum)
                .Where(type => type.Namespace is not null &&
                    (type.Namespace.EndsWith(".Enumerations", StringComparison.Ordinal) ||
                    type.Namespace.EndsWith(".Enums", StringComparison.Ordinal)))
                .Select(type => type.FullName),
            Is.Empty);

        [Test]
        public void CustomExceptionsShouldFollowNamingIfAnyExist() => Assert.That(
            productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type => type.IsSubclassOf(typeof(Exception)))
                .Where(type => Equals(type.Namespace, "HoneyGain.Orchestrator"))
                .Where(type => !type.Name.EndsWith("Exception", StringComparison.Ordinal))
                .Select(type => type.FullName),
            Is.Empty);

        [Test]
        public void ProductionAssemblyShouldNotReferenceTestAssemblies() => Assert.That(
            productionAssemblies.SelectMany(assembly => assembly.GetReferencedAssemblies())
                .Select(reference => reference.Name)
                .Where(name => name is not null && name.Contains("Tests", StringComparison.Ordinal)),
            Is.Empty);

        [Test]
        public void MappingTypesShouldOnlyBeInMappingNamespace() => Assert.That(
            productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type => type.Name.EndsWith("MappingExtensions", StringComparison.Ordinal))
                .Where(type => type.Namespace is null ||
                    !type.Namespace.EndsWith(".Mapping", StringComparison.Ordinal))
                .Select(type => type.FullName),
            Is.Empty);

        [Test]
        public void LoggingTypesShouldOnlyBeInLoggingNamespace() => Assert.That(
            productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type => type.Name is "MyOperation" or "MyLogInfoKey")
                .Where(type => !Equals(type.Namespace, "HoneyGain.Orchestrator.Logging"))
                .Select(type => type.FullName),
            Is.Empty);

        [Test]
        public void ApiTypesShouldNotDependOnPersistenceNamespacesDirectly() => Assert.That(
            productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type => type.Namespace is not null &&
                    type.Namespace.StartsWith("HoneyGain.Orchestrator.Api", StringComparison.Ordinal))
                .SelectMany(type => GetReferencedTypeNames(type))
                .Where(name => name.Contains("DataObjects", StringComparison.Ordinal) ||
                    name.Contains("EntityFrameworkCore", StringComparison.Ordinal))
                .Distinct(),
            Is.Empty);

        [Test]
        public void NoProductionTypeShouldBeNamedWithForbiddenPrefixes() => Assert.That(
            productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type => type.Name.StartsWith("Helper", StringComparison.OrdinalIgnoreCase) ||
                    type.Name.StartsWith("Util", StringComparison.OrdinalIgnoreCase) ||
                    type.Name.StartsWith("Common", StringComparison.OrdinalIgnoreCase) ||
                    type.Name.StartsWith("Misc", StringComparison.OrdinalIgnoreCase))
                .Select(type => type.FullName),
            Is.Empty);

        private static string GetTypeName(Type type)
        {
            string? fullName = type.FullName;

            if (fullName is not null)
            {
                return fullName;
            }

            return type.Name;
        }

        private static Type[] ControllerTypes() =>
            productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type => Equals(type.Namespace, "HoneyGain.Orchestrator.Api.Controllers"))
                .Where(type => !type.IsNested)
                .ToArray();

        private static string[] GetReferencedTypeNames(Type type)
        {
            string[] fieldTypes = type.GetFields(
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.Static)
                .Select(field => GetTypeName(field.FieldType))
                .ToArray();
            string[] propertyTypes = type.GetProperties()
                .Select(property => GetTypeName(property.PropertyType))
                .ToArray();
            string[] constructorTypes = type.GetConstructors()
                .SelectMany(constructor => constructor.GetParameters())
                .Select(parameter => GetTypeName(parameter.ParameterType))
                .ToArray();

            return fieldTypes.Concat(propertyTypes).Concat(constructorTypes).ToArray();
        }
    }
}
