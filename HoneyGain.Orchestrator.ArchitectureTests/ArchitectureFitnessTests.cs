using System;
using System.Linq;
using Assembly = System.Reflection.Assembly;
using Type = System.Type;

using ArchUnitNET.Domain;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using ArchUnitNET.Loader;
using ArchUnitNET.NUnit;

using NUnit.Framework;

namespace HoneyGain.Orchestrator.ArchitectureTests
{
    [TestFixture]
    public sealed class ArchitectureFitnessTests
    {
        private static readonly Assembly[] productionAssemblies = [typeof(Startup).Assembly];

        private static readonly Architecture architecture = new ArchLoader()
            .LoadAssemblies(productionAssemblies)
            .Build();

        [TestCase("HoneyGain.Orchestrator.Api.Controllers")]
        [TestCase("HoneyGain.Orchestrator.DataAccess.DataObjects")]
        [TestCase("HoneyGain.Orchestrator.Service.Models")]
        [TestCase("HoneyGain.Orchestrator.Service.Mapping")]
        public void ArchitectureLayersShouldContainTypes(string namespaceName)
            => Types()
                .That()
                .ResideInNamespace(namespaceName)
                .Should()
                .Exist()
                .Check(architecture);

        [Test]
        public void ControllersShouldNotDependOnPersistenceEntities()
            => Types()
                .That()
                .ResideInNamespace("HoneyGain.Orchestrator.Api.Controllers")
                .Should()
                .NotDependOnAny(Types().That().ResideInNamespace("HoneyGain.Orchestrator.DataAccess.DataObjects"))
                .Check(architecture);

        [Test]
        public void PersistenceEntitiesShouldNotDependOnApplicationServices()
            => Types()
                .That()
                .ResideInNamespace("HoneyGain.Orchestrator.DataAccess.DataObjects")
                .Should()
                .NotDependOnAny(Types().That().ResideInNamespace("HoneyGain.Orchestrator.Service"))
                .Check(architecture);

        [Test]
        public void ServiceModelsShouldNotDependOnPersistenceEntities()
            => Types()
                .That()
                .ResideInNamespace("HoneyGain.Orchestrator.Service.Models")
                .Should()
                .NotDependOnAny(Types().That().ResideInNamespace("HoneyGain.Orchestrator.DataAccess.DataObjects"))
                .Check(architecture);

        [Test]
        public void MappingCodeShouldNotDependOnHttpContracts()
            => Types()
                .That()
                .ResideInNamespace("HoneyGain.Orchestrator.Service.Mapping")
                .Should()
                .NotDependOnAny(Types().That().ResideInNamespace("HoneyGain.Orchestrator.Api"))
                .Check(architecture);

        [Test]
        public void ProductionAssemblyInventoryShouldMatchTheDeclaredProjects() => Assert.That(
            productionAssemblies.Select(static assembly => assembly.GetName().Name),
            Is.EquivalentTo(ArchitectureTestSources.ProductionAssemblyNames));

        [TestCase("HoneyGain.Orchestrator.Api.Controllers", "NuciDAL")]
        [TestCase("HoneyGain.Orchestrator.Api.Controllers", "HoneyGain.Orchestrator.Service.Mapping")]
        [TestCase("HoneyGain.Orchestrator.Service.Models", "HoneyGain.Orchestrator.Api")]
        [TestCase("HoneyGain.Orchestrator.Service.Models", "NuciDAL")]
        [TestCase("HoneyGain.Orchestrator.DataAccess.DataObjects", "HoneyGain.Orchestrator.Api")]
        [TestCase("HoneyGain.Orchestrator.DataAccess.DataObjects", "Microsoft.AspNetCore")]
        [TestCase("HoneyGain.Orchestrator.Service.Mapping", "HoneyGain.Orchestrator.Api")]
        public void DocumentedLayersShouldNotDependOnForbiddenNamespaces(string source, string forbidden)
        {
            Assert.That(
                productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                    .Any(type => type.Namespace is not null &&
                        (Equals(type.Namespace, source) || type.Namespace.StartsWith(source + ".", StringComparison.Ordinal))),
                $"The source boundary {source} must contain types.");

            Types().That().ResideInNamespace(source)
                .Should().NotDependOnAny(Types().That().ResideInNamespace(forbidden))
                .Check(architecture);
        }

        [Test]
        public void ControllersShouldOnlyDependOnServiceInterfaces()
        {
            Type[] controllers = productionAssemblies.SelectMany(static assembly => assembly.GetTypes())
                .Where(static type => Equals(type.Namespace, "HoneyGain.Orchestrator.Api.Controllers"))
                .ToArray();

            Assert.That(controllers, Is.Not.Empty);
            Assert.That(
                controllers.SelectMany(static type => type.GetConstructors())
                    .SelectMany(static constructor => constructor.GetParameters())
                    .Where(static parameter => parameter.ParameterType.Namespace is not null &&
                        parameter.ParameterType.Namespace.StartsWith("HoneyGain.Orchestrator.Service", StringComparison.Ordinal))
                    .Where(static parameter => !parameter.ParameterType.IsInterface)
                    .Select(static parameter => $"{parameter.Member.DeclaringType!.Name}: {parameter.Name}"),
                Is.Empty,
                "Controllers must use service interfaces, not implementations.");
        }
    }
}
