using AutoMapper;
using FluentAssertions;
using Million.Api.Application.Interfaces;
using Million.Api.Application.Services;
using Million.Api.Domain.Repositories;
using Million.Api.Tests.Helpers;
using Million.Api.Application.DTOs;
using Million.Api.Domain.Entities;
using Million.Api.Domain.Errors.Owner;
using Moq;
using NUnit.Framework;

namespace Million.Api.Tests.Application.Services;

[TestFixture]
public class OwnerServiceTests
{
    private Mock<IOwnerRepository> _ownerRepositoryMock;
    private Mock<IPropertyRepository> _propertyRepositoryMock;
    private Mock<IMapper> _mapperMock;
    private IOwnerService _ownerService;

    [SetUp]
    public void SetUp()
    {
        _ownerRepositoryMock = new Mock<IOwnerRepository>();
        _propertyRepositoryMock = new Mock<IPropertyRepository>();
        _mapperMock = new Mock<IMapper>();
        
        _ownerService = new OwnerService(
            _ownerRepositoryMock.Object,
            _propertyRepositoryMock.Object,
            _mapperMock.Object
        );
    }

    [TestFixture]
    public class GetOwnersAsyncTests : OwnerServiceTests
    {
        [Test]
        public async Task GetOwnersAsync_ShouldReturnAllOwners()
        {
            // Arrange
            var owners = new List<Owner> { TestDataBuilder.CreateValidOwner() };
            var ownerDtos = new List<OwnerDto> 
            { 
                new OwnerDto("id", "name", "address", "phone", DateTime.Now) 
            };
            
            _ownerRepositoryMock
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(owners);

            _mapperMock
                .Setup(x => x.Map<IEnumerable<OwnerDto>>(owners))
                .Returns(ownerDtos);

            // Act
            var result = await _ownerService.GetOwnersAsync();

            // Assert
            result.Should().NotBeEmpty();
            result.Should().HaveCount(1);
        }
    }

    [TestFixture]
    public class GetOwnerByIdAsyncTests : OwnerServiceTests
    {
        [Test]
        public async Task GetOwnerByIdAsync_WithExistingId_ShouldReturnOwner()
        {
            // Arrange
            var ownerId = "test-owner-id";
            var owner = TestDataBuilder.CreateValidOwner(ownerId);
            var ownerDto = new OwnerDto(ownerId, "name", "address", "phone", DateTime.Now);
            
            _ownerRepositoryMock
                .Setup(x => x.GetByIdAsync(ownerId))
                .ReturnsAsync(owner);

            _mapperMock
                .Setup(x => x.Map<OwnerDto>(owner))
                .Returns(ownerDto);

            // Act
            var result = await _ownerService.GetOwnerByIdAsync(ownerId);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(ownerId);
        }

        [Test]
        public async Task GetOwnerByIdAsync_WithNonExistingId_ShouldReturnNull()
        {
            // Arrange
            var ownerId = "non-existing-id";
            
            _ownerRepositoryMock
                .Setup(x => x.GetByIdAsync(ownerId))
                .ReturnsAsync((Owner?)null);

            // Act
            var result = await _ownerService.GetOwnerByIdAsync(ownerId);

            // Assert
            result.Should().BeNull();
        }
    }

    [TestFixture]
    public class CreateOwnerAsyncTests : OwnerServiceTests
    {
        [Test]
        public async Task CreateOwnerAsync_WithValidData_ShouldReturnCreatedOwner()
        {
            // Arrange
            var createOwnerDto = TestDataBuilder.CreateValidOwnerRequest();
            var owner = TestDataBuilder.CreateValidOwner();
            var createdOwner = TestDataBuilder.CreateValidOwner("created-id");
            var ownerDto = new OwnerDto("created-id", "name", "address", "phone", DateTime.Now);
            
            _mapperMock
                .Setup(x => x.Map<Owner>(createOwnerDto))
                .Returns(owner);

            _ownerRepositoryMock
                .Setup(x => x.CreateAsync(It.IsAny<Owner>()))
                .ReturnsAsync(createdOwner);

            _mapperMock
                .Setup(x => x.Map<OwnerDto>(createdOwner))
                .Returns(ownerDto);

            // Act      
            var result = await _ownerService.CreateOwnerAsync(createOwnerDto);  

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be("created-id");
        }
    }

    [TestFixture]
    public class UpdateOwnerAsyncTests : OwnerServiceTests
    {
        [Test]
        public async Task UpdateOwnerAsync_WithValidData_ShouldReturnUpdatedOwner()
        {
            // Arrange
            var ownerId = "test-owner-id";
            var updateDto = new UpdateOwnerDto("Updated Owner", "Updated Address", "9876543210", DateTime.Now.AddYears(-30));
            var existingOwner = TestDataBuilder.CreateValidOwner(ownerId);
            var updatedOwner = TestDataBuilder.CreateValidOwner(ownerId);
            var ownerDto = new OwnerDto(ownerId, "Updated Owner", "Updated Address", "9876543210", DateTime.Now.AddYears(-30));
            
            _ownerRepositoryMock
                .Setup(x => x.GetByIdAsync(ownerId))
                .ReturnsAsync(existingOwner);

            _ownerRepositoryMock
                .Setup(x => x.UpdateAsync(ownerId, It.IsAny<Owner>()))
                .ReturnsAsync(updatedOwner);

            _mapperMock
                .Setup(x => x.Map<OwnerDto>(updatedOwner))
                .Returns(ownerDto);

            // Act
            var result = await _ownerService.UpdateOwnerAsync(ownerId, updateDto);

            // Assert
            result.Should().NotBeNull();
            result!.Name.Should().Be("Updated Owner");
        }

        [Test]
        public async Task UpdateOwnerAsync_WithNonExistingOwner_ShouldReturnNull()
        {
            // Arrange
            var ownerId = "non-existing-id";
            var updateDto = new UpdateOwnerDto("Updated Owner", "Updated Address", "9876543210", DateTime.Now.AddYears(-30));
            
            _ownerRepositoryMock
                .Setup(x => x.GetByIdAsync(ownerId))
                .ReturnsAsync((Owner?)null);

            // Act
            var result = await _ownerService.UpdateOwnerAsync(ownerId, updateDto);

            // Assert
            result.Should().BeNull();
        }
    }

    [TestFixture]
    public class DeleteOwnerAsyncTests : OwnerServiceTests
    {
        [Test]
        public async Task DeleteOwnerAsync_WithOwnerWithoutProperties_ShouldReturnSuccess()
        {
            // Arrange
            var ownerId = "test-owner-id";
            
            _ownerRepositoryMock
                .Setup(x => x.ExistsAsync(ownerId))
                .ReturnsAsync(true);

            _propertyRepositoryMock
                .Setup(x => x.HasPropertiesByOwnerIdAsync(ownerId))
                .ReturnsAsync(false);

            _ownerRepositoryMock
                .Setup(x => x.DeleteAsync(ownerId))
                .ReturnsAsync(true);

            // Act
            var result = await _ownerService.DeleteOwnerAsync(ownerId);

            // Assert
            result.ShouldBeSuccessful();
            result.Value.Should().BeTrue();
        }

        [Test]
        public async Task DeleteOwnerAsync_WithOwnerWithProperties_ShouldReturnFailure()
        {
            // Arrange
            var ownerId = "test-owner-id";
            
            _ownerRepositoryMock
                .Setup(x => x.ExistsAsync(ownerId))
                .ReturnsAsync(true);

            _propertyRepositoryMock
                .Setup(x => x.HasPropertiesByOwnerIdAsync(ownerId))
                .ReturnsAsync(true);

            // Act
            var result = await _ownerService.DeleteOwnerAsync(ownerId);

            // Assert
            result.ShouldBeFailure();
            result.Error.Should().Be(OwnerErrors.HasAssociatedProperties);
        }

        [Test]
        public async Task DeleteOwnerAsync_WithNonExistingOwner_ShouldReturnFailure()
        {
            // Arrange
            var ownerId = "non-existing-id";
            
            _ownerRepositoryMock
                .Setup(x => x.ExistsAsync(ownerId))
                .ReturnsAsync(false);

            // Act
            var result = await _ownerService.DeleteOwnerAsync(ownerId);

            // Assert
            result.ShouldBeFailure();
            result.Error.Should().Be(OwnerErrors.NotFound);
        }
    }
}