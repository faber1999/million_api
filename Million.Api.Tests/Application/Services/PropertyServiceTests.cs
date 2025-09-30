using AutoMapper;
using FluentAssertions;
using Million.Api.Application.Interfaces;
using Million.Api.Application.Services;
using Million.Api.Domain.Repositories;
using Million.Api.Tests.Helpers;
using Million.Api.Application.DTOs;
using Million.Api.Domain.Entities;
using Moq;
using NUnit.Framework;

namespace Million.Api.Tests.Application.Services;

[TestFixture]
public class PropertyServiceTests
{
    private Mock<IPropertyRepository> _propertyRepositoryMock;
    private Mock<IOwnerRepository> _ownerRepositoryMock;
    private Mock<IMapper> _mapperMock;
    private IPropertyService _propertyService;

    [SetUp]
    public void SetUp()
    {
        _propertyRepositoryMock = new Mock<IPropertyRepository>();
        _ownerRepositoryMock = new Mock<IOwnerRepository>();
        _mapperMock = new Mock<IMapper>();
        
        _propertyService = new PropertyService(
            _propertyRepositoryMock.Object,
            _ownerRepositoryMock.Object,
            _mapperMock.Object
        );
    }

    [TestFixture]
    public class GetPropertiesAsyncTests : PropertyServiceTests
    {
        [Test]
        public async Task GetPropertiesAsync_WithValidFilter_ShouldReturnPagedResult()
        {
            // Arrange
            var filter = TestDataBuilder.CreatePropertyFilter();
            var properties = new List<Property> { TestDataBuilder.CreateValidProperty() };
            var propertyDto = new PropertyDto("id", "ownerId", "name", "address", 100000, "image", "ownerName");
            
            // Necesitamos configurar el mapper para el filtro también
            _mapperMock
                .Setup(x => x.Map<Million.Api.Domain.ValueObjects.PropertyFilter>(filter))
                .Returns(new Million.Api.Domain.ValueObjects.PropertyFilter());
            
            _propertyRepositoryMock
                .Setup(x => x.GetFilteredAsync(It.IsAny<Million.Api.Domain.ValueObjects.PropertyFilter>()))
                .ReturnsAsync((properties, 1L));

            _ownerRepositoryMock
                .Setup(x => x.GetByIdAsync(It.IsAny<string>()))
                .ReturnsAsync(TestDataBuilder.CreateValidOwner());

            _mapperMock
                .Setup(x => x.Map<PropertyDto>(It.IsAny<Property>()))
                .Returns(propertyDto);

            // Act
            var result = await _propertyService.GetPropertiesAsync(filter);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().NotBeEmpty();
        }
    }

    [TestFixture]
    public class GetPropertyByIdAsyncTests : PropertyServiceTests
    {
        [Test]
        public async Task GetPropertyByIdAsync_WithExistingId_ShouldReturnProperty()
        {
            // Arrange
            var propertyId = "test-property-id";
            var property = TestDataBuilder.CreateValidProperty(propertyId);
            var owner = TestDataBuilder.CreateValidOwner();
            var propertyDto = new PropertyDto(propertyId, "ownerId", "name", "address", 100000, "image", "ownerName");
            
            _propertyRepositoryMock
                .Setup(x => x.GetByIdAsync(propertyId))
                .ReturnsAsync(property);

            _ownerRepositoryMock
                .Setup(x => x.GetByIdAsync(property.IdOwner))
                .ReturnsAsync(owner);

            _mapperMock
                .Setup(x => x.Map<PropertyDto>(property))
                .Returns(propertyDto);

            // Act
            var result = await _propertyService.GetPropertyByIdAsync(propertyId);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(propertyId);
        }

        [Test]
        public async Task GetPropertyByIdAsync_WithNonExistingId_ShouldReturnNull()
        {
            // Arrange
            var propertyId = "non-existing-id";
            
            _propertyRepositoryMock
                .Setup(x => x.GetByIdAsync(propertyId))
                .ReturnsAsync((Property?)null);

            // Act
            var result = await _propertyService.GetPropertyByIdAsync(propertyId);

            // Assert
            result.Should().BeNull();
        }
    }

    [TestFixture]
    public class CreatePropertyAsyncTests : PropertyServiceTests
    {
        [Test]
        public async Task CreatePropertyAsync_WithValidData_ShouldReturnSuccessResult()
        {
            // Arrange
            var createPropertyDto = TestDataBuilder.CreateValidPropertyRequest();
            var owner = TestDataBuilder.CreateValidOwner();
            var property = TestDataBuilder.CreateValidProperty();
            var createdProperty = TestDataBuilder.CreateValidProperty("created-id");
            var propertyDto = new PropertyDto("created-id", "ownerId", "name", "address", 100000, "image", "ownerName");
            
            _ownerRepositoryMock
                .Setup(x => x.GetByIdAsync(createPropertyDto.IdOwner))
                .ReturnsAsync(owner);

            _mapperMock
                .Setup(x => x.Map<Property>(createPropertyDto))
                .Returns(property);

            _propertyRepositoryMock
                .Setup(x => x.CreateAsync(It.IsAny<Property>()))
                .ReturnsAsync(createdProperty);

            _mapperMock
                .Setup(x => x.Map<PropertyDto>(createdProperty))
                .Returns(propertyDto);

            // Act
            var result = await _propertyService.CreatePropertyAsync(createPropertyDto);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be("created-id");
        }

        [Test]
        public async Task CreatePropertyAsync_WithNonExistingOwner_ShouldReturnPropertyWithNullOwnerName()
        {
            // Arrange
            var createPropertyDto = TestDataBuilder.CreateValidPropertyRequest();
            var property = TestDataBuilder.CreateValidProperty();
            var createdProperty = TestDataBuilder.CreateValidProperty("created-id");
            
            _ownerRepositoryMock
                .Setup(x => x.GetByIdAsync(createPropertyDto.IdOwner))
                .ReturnsAsync((Owner?)null);

            _mapperMock
                .Setup(x => x.Map<Property>(createPropertyDto))
                .Returns(property);

            _propertyRepositoryMock
                .Setup(x => x.CreateAsync(It.IsAny<Property>()))
                .ReturnsAsync(createdProperty);

            _mapperMock
                .Setup(x => x.Map<PropertyDto>(createdProperty))
                .Returns(new PropertyDto("created-id", "ownerId", "name", "address", 100000, "image", null));

            // Act
            var result = await _propertyService.CreatePropertyAsync(createPropertyDto);

            // Assert
            result.Should().NotBeNull();
            result.OwnerName.Should().BeNull();
        }
    }

    [TestFixture]
    public class UpdatePropertyAsyncTests : PropertyServiceTests
    {
        [Test]
        public async Task UpdatePropertyAsync_WithValidData_ShouldReturnUpdatedProperty()
        {
            // Arrange
            var propertyId = "test-property-id";
            var updateDto = new UpdatePropertyDto("Updated Property", "Updated Address", 300000, "updated-image.jpg");
            var existingProperty = TestDataBuilder.CreateValidProperty(propertyId);
            var updatedProperty = TestDataBuilder.CreateValidProperty(propertyId);
            var propertyDto = new PropertyDto(propertyId, "ownerId", "Updated Property", "Updated Address", 300000, "updated-image.jpg", "ownerName");
            
            _propertyRepositoryMock
                .Setup(x => x.GetByIdAsync(propertyId))
                .ReturnsAsync(existingProperty);

            _propertyRepositoryMock
                .Setup(x => x.UpdateAsync(propertyId, It.IsAny<Property>()))
                .ReturnsAsync(updatedProperty);

            _ownerRepositoryMock
                .Setup(x => x.GetByIdAsync(It.IsAny<string>()))
                .ReturnsAsync(TestDataBuilder.CreateValidOwner());

            _mapperMock
                .Setup(x => x.Map<PropertyDto>(updatedProperty))
                .Returns(propertyDto);

            // Act
            var result = await _propertyService.UpdatePropertyAsync(propertyId, updateDto);

            // Assert
            result.Should().NotBeNull();
            result!.Name.Should().Be("Updated Property");
        }
    }

    [TestFixture]
    public class DeletePropertyAsyncTests : PropertyServiceTests
    {
        [Test]
        public async Task DeletePropertyAsync_WithExistingProperty_ShouldReturnSuccess()
        {
            // Arrange
            var propertyId = "test-property-id";
            
            _propertyRepositoryMock
                .Setup(x => x.DeleteAsync(propertyId))
                .ReturnsAsync(true);

            // Act
            var result = await _propertyService.DeletePropertyAsync(propertyId);

            // Assert
            result.Should().BeTrue();
        }
    }
}