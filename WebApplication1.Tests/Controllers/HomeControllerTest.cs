using Microsoft.AspNetCore.Mvc;
using WebApplication1.Controllers;

namespace WebApplication1.Tests.Controllers
{
  public class HomeControllerTest
  {
    [Fact]
    public void Index_Returns_ViewResult()
    {
      // Arrange
      var controller = new HomeController();

      // Act
      var result = controller.Index();

      // Assert
      Assert.IsType<ViewResult>(result);
    }
  }
}
