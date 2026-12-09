using System;
using System.Linq;
using Assembly = System.Reflection.Assembly;
using Type = System.Type;

using ArchUnitNET.Domain;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using ArchUnitNET.Loader;
using ArchUnitNET.NUnit;

using NUnit.Framework;

namespace HoneygainGatherersOrchestrator.ArchitectureTests
{
    [TestFixture]
    public sealed class ArchitectureFitnessTests
    {
        private static readonly Assembly[] productionAssemblies = [typeof(Startup).Assembly];

        private static readonly Architecture architecture = new ArchLoader()
            .LoadAssemblies(productionAssemblies)
            .Build();

        [TestCase("HoneygainGatherersOrchestrator.Api.Controllers")]
        [TestCase("HoneygainGatherersOrchestrator.DataAccess.DataObjects")]
        [TestCase("HoneygainGatherersOrchestrator.Service.Models")]
        [TestCase("HoneygainGatherersOrchestrator.Service.Mapping")]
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
                .ResideInNamespace("HoneygainGatherersOrchestrator.Api.Controllers")
                .Should()
                .NotDependOnAny(Types().That().ResideInNamespace("HoneygainGatherersOrchestrator.DataAccess.DataObjects"))
                .Check(architecture);

        [Test]
        public void PersistenceEntitiesShouldNotDependOnApplicationServices()
            => Types()
                .That()
                .ResideInNamespace("HoneygainGatherersOrchestrator.DataAccess.DataObjects")
                .Should()
                .NotDependOnAny(Types().That().ResideInNamespace("HoneygainGatherersOrchestrator.Service"))
                .Check(architecture);

        [Test]
        public void ServiceModelsShouldNotDependOnPersistenceEntities()
            => Types()
                .That()
                .ResideInNamespace("HoneygainGatherersOrchestrator.Service.Models")
                .Should()
                .NotDependOnAny(Types().That().ResideInNamespace("HoneygainGatherersOrchestrator.DataAccess.DataObjects"))
                .Check(architecture);

        [Test]
        public void MappingCodeShouldNotDependOnHttpContracts()
            => Types()
                .That()
                .ResideInNamespace("HoneygainGatherersOrchestrator.Service.Mapping")
                .Should()
                .NotDependOnAny(Types().That().ResideInNamespace("HoneygainGatherersOrchestrator.Api"))
                .Check(architecture);

        [Test]
        public void ProductionAssemblyInventoryShouldMatchTheDeclaredProjects() => Assert.That(
            productionAssemblies.Select(assembly => assembly.GetName().Name),
            Is.EquivalentTo(ArchitectureTestSources.ProductionAssemblyNames));

        [TestCase("HoneygainGatherersOrchestrator.Api.Controllers", "NuciDAL")]
        [TestCase("HoneygainGatherersOrchestrator.Api.Controllers", "HoneygainGatherersOrchestrator.Service.Mapping")]
        [TestCase("HoneygainGatherersOrchestrator.Service.Models", "HoneygainGatherersOrchestrator.Api")]
        [TestCase("HoneygainGatherersOrchestrator.Service.Models", "NuciDAL")]
        [TestCase("HoneygainGatherersOrchestrator.DataAccess.DataObjects", "HoneygainGatherersOrchestrator.Api")]
        [TestCase("HoneygainGatherersOrchestrator.DataAccess.DataObjects", "Microsoft.AspNetCore")]
        [TestCase("HoneygainGatherersOrchestrator.Service.Mapping", "HoneygainGatherersOrchestrator.Api")]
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
            Type[] controllers = productionAssemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type => Equals(type.Namespace, "HoneygainGatherersOrchestrator.Api.Controllers"))
                .ToArray();

            Assert.That(controllers, Is.Not.Empty);
            Assert.That(
                controllers.SelectMany(type => type.GetConstructors())
                    .SelectMany(constructor => constructor.GetParameters())
                    .Where(parameter => parameter.ParameterType.Namespace is not null &&
                        parameter.ParameterType.Namespace.StartsWith("HoneygainGatherersOrchestrator.Service", StringComparison.Ordinal))
                    .Where(parameter => !parameter.ParameterType.IsInterface)
                    .Select(parameter => $"{parameter.Member.DeclaringType!.Name}: {parameter.Name}"),
                Is.Empty,
                "Controllers must use service interfaces, not implementations.");
        }
    }
}
