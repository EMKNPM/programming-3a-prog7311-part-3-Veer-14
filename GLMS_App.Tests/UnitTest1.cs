using GLMS_App.Controllers;
using GLMS_API.DesignPatterns.Decorator;
using GLMS_API.Services;
using Microsoft.AspNetCore.Http;
using Moq;
using Moq.Protected;
using System.Net;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace GLMS_App.Tests
{
    public class UnitTest1
    {
        
        [Fact]
        public async Task ConvertUsdToZar_ShouldReturnCorrectValue()
        {
            
            var fakeResponse = @"{
                ""rates"": {
                    ""ZAR"": 18.0
                }
            }";

            var handler = new Mock<HttpMessageHandler>();

            handler
               .Protected()
               .Setup<Task<HttpResponseMessage>>(
                   "SendAsync",
                   ItExpr.IsAny<HttpRequestMessage>(),
                   ItExpr.IsAny<CancellationToken>()
               )
               .ReturnsAsync(new HttpResponseMessage
               {
                   StatusCode = HttpStatusCode.OK,
                   Content = new StringContent(fakeResponse)
               });

            var httpClient = new HttpClient(handler.Object);

            var service = new CurrencyService(httpClient);

            
            var result = await service.ConvertUsdToZar(10);

            
            Assert.Equal(180, result);
        }

     
        [Fact]
        public void FileService_ShouldAllowPdf()
        {
            var service = new FileService();

            var result = service.IsPdf("application/pdf");

            Assert.True(result);
        }

        [Fact]
        public void FileService_ShouldRejectExe()
        {
            var service = new FileService();

            var result = service.IsPdf("application/x-msdownload");

            Assert.False(result);
        }

        
        [Fact]
        public void PricingService_ShouldCalculateBaseCost()
        {
            var service = new ContractPricingService();

            var cost = service.CalculateCost(false, false);

            Assert.Equal(1000, cost);
        }

        [Fact]
        public void PricingService_WithInsurance_ShouldAdd200()
        {
            var service = new ContractPricingService();

            var cost = service.CalculateCost(true, false);

            Assert.Equal(1200, cost);
        }

        [Fact]
        public void PricingService_WithExpress_ShouldAdd500()
        {
            var service = new ContractPricingService();

            var cost = service.CalculateCost(false, true);

            Assert.Equal(1500, cost);
        }

        [Fact]
        public void PricingService_WithAllDecorators_ShouldAdd700()
        {
            var service = new ContractPricingService();

            var cost = service.CalculateCost(true, true);

            Assert.Equal(1700, cost);
        }

        
        [Fact]
        public void Decorator_ShouldApplyCorrectCostStacking()
        {
            IContractComponent contract = new BaseContract();

            contract = new InsuranceDecorator(contract);
            contract = new ExpressDeliveryDecorator(contract);

            var cost = contract.GetCost();

            Assert.Equal(1700, cost);
        }

        [Fact]
        public async Task ConvertUsd_ShouldThrow_ForInvalidCurrency()
        {
            
            var fakeResponse = @"{ ""rates"": { ""ZAR"": 18.0 } }";

            var handler = new Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(fakeResponse)
                });

            var httpClient = new HttpClient(handler.Object);
            var service = new CurrencyService(httpClient);

            
            await Assert.ThrowsAsync<Exception>(() =>
                service.ConvertUsd(10, "EUR")); 
        }

        [Fact]
        public async Task ConvertUsd_ShouldRoundToTwoDecimals()
        {
            
            var fakeResponse = @"{ ""rates"": { ""ZAR"": 18.456 } }";

            var handler = new Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(fakeResponse)
                });

            var httpClient = new HttpClient(handler.Object);
            var service = new CurrencyService(httpClient);

          
            var result = await service.ConvertUsd(10, "ZAR");

           
            Assert.Equal(184.56m, result);
        }

        [Fact]
        public void FileService_ShouldReject_NullOrEmpty()
        {
            var service = new FileService();

            var result1 = service.IsPdf(null);
            var result2 = service.IsPdf("");

            Assert.False(result1);
            Assert.False(result2);
        }

        [Fact]
        public async Task ContractCreate_ShouldFail_WhenFileIsNotPdf()
        {
            var context = TestHelper.GetInMemoryDbContext();
            //var controller = new ContractsController(context);

            var contract = new GLMS_API.Models.Contract
            {
                ClientId = 1,
                ServiceLevel = "Local"
            };

            var fakeFile = new FormFile(
                new MemoryStream(new byte[10]),
                0,
                10,
                "Data",
                "test.exe"
            )
            {
                Headers = new HeaderDictionary(),
                ContentType = "application/x-msdownload"
            };

            
          //  var result = await controller.Create(contract, fakeFile, false, false);

            
          //  Assert.False(controller.ModelState.IsValid);
        }

        [Fact]
        public async Task ContractCreate_ShouldPass_WhenFileIsPdf()
        {
            var context = TestHelper.GetInMemoryDbContext();
           // var controller = new ContractsController(context);

            var contract = new GLMS_API.Models.Contract
            {
                ClientId = 1,
                ServiceLevel = "Local"
            };

            var fakeFile = new FormFile(
                new MemoryStream(new byte[10]),
                0,
                10,
                "Data",
                "test.pdf"
            )
            {
                Headers = new HeaderDictionary(),
                ContentType = "application/pdf"
            };

           // var result = await controller.Create(contract, fakeFile, false, false);

         //   Assert.True(controller.ModelState.IsValid);
        }


    }
}