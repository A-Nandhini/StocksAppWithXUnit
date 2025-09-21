using ServiceContracts;
using ServiceContracts.DTO;
using Services;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace Tests
{
    public class StockServiceTests
    {
        private readonly ITestOutputHelper _output;
        private readonly IStockService _stockService;

        public StockServiceTests(ITestOutputHelper output)
        {
            _output = output;
            _stockService = new StockService();
        }

        #region CreatBuyOrder tests
        [Fact]
        public void CreateBuyOrder_NullRequest()
        {
            BuyOrderRequest? buyOrderRequest = null;
            Assert.Throws<ArgumentNullException>(() => _stockService.CreateBuyOrder(buyOrderRequest));
        }

            [Fact]
        public void CreateBuyOrder_0buyOrderQuantity()
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest() { Quantity = 0 };
            Assert.Throws<ArgumentException>(() => _stockService.CreateBuyOrder(buyOrderRequest));
        }
        [Theory] //Use [Theory] instead of [Fact]; so that, you can pass parameters to the test method
        [InlineData(100001)] //passing parameters to the tet method
        public void CreateBuyOrder_QuantityIsGreaterThanMaximum(uint buyOrderQuantity)
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", Price = 1, Quantity = buyOrderQuantity };

            Assert.Throws<ArgumentException>(() =>
            {
                _stockService.CreateBuyOrder(buyOrderRequest);
            });
        }
        [Theory]
        [InlineData(0)]
        public void CreateBuyOrder_PriceIsLessThanMinimum(uint buyOrderPrice)
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", Price = buyOrderPrice, Quantity = 1 };

            Assert.Throws<ArgumentException>(() =>
            {
                _stockService.CreateBuyOrder(buyOrderRequest);
            });
        }
        [Theory]
        [InlineData(10001)]
        public void CreateBuyOrder_PriceIsGreaterThanMaximum(uint buyOrderQuantity)
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", Price = 1, Quantity = buyOrderQuantity };

            Assert.Throws<ArgumentException>(() =>
            {
                _stockService.CreateBuyOrder(buyOrderRequest);
            });
        }
        [Fact]
        public void CreateBuyOrder_StockSymbolIsNull()
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest() { StockSymbol = null, Price = 1, Quantity = 1 };

            Assert.Throws<ArgumentException>(() =>
            {
                _stockService.CreateBuyOrder(buyOrderRequest);
            });
        }
        [Fact]
        public void CreateBuyOrder_DateOfOrderIsLessThanYear2000()
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", DateAndTimeOfOrder = Convert.ToDateTime("1999-12-31"), Price = 1, Quantity = 1 };

            Assert.Throws<ArgumentException>(() =>
            {
                _stockService.CreateBuyOrder(buyOrderRequest);
            });
        }
        [Fact]
        public void CreateBuyOrder_ValidData_ToBeSuccessful()
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", DateAndTimeOfOrder = Convert.ToDateTime("2024-12-31"), Price = 1, Quantity = 1 };

            BuyOrderResponse buyOrderResponseFromCreate = _stockService.CreateBuyOrder(buyOrderRequest);
            Assert.NotEqual(Guid.Empty, buyOrderResponseFromCreate.BuyOrderID);
        }

        #endregion

        #region CreateSellOrder Tests
        [Fact]
        public void CreateSellOrder_NullRequest()
        {
            SellOrderRequest? sellOrderRequest = null;
            Assert.Throws<ArgumentNullException>(() => _stockService.CreateSellOrder(sellOrderRequest) );
        }

        [Fact]
        public void CreateSellOrder_0buyOrderQuantity()
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest() { Quantity = 0 };
            Assert.Throws<ArgumentException>(() => _stockService.CreateSellOrder(sellOrderRequest));
        }
        [Theory] //Use [Theory] instead of [Fact]; so that, you can pass parameters to the test method
        [InlineData(100001)] //passing parameters to the tet method
        public void CreateSellOrder_QuantityIsGreaterThanMaximum(uint buyOrderQuantity)
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", Price = 1, Quantity = buyOrderQuantity };

            Assert.Throws<ArgumentException>(() =>
            {
                _stockService.CreateSellOrder(sellOrderRequest);
            });
        }
        [Theory]
        [InlineData(0)]
        public void CreateSellOrder_PriceIsLessThanMinimum(uint buyOrderPrice)
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", Price = buyOrderPrice, Quantity = 1 };

            Assert.Throws<ArgumentException>(() =>
            {
                _stockService.CreateSellOrder(sellOrderRequest);
            });
        }
        [Theory]
        [InlineData(10001)]
        public void CreateSellOrder_PriceIsGreaterThanMaximum(uint buyOrderQuantity)
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", Price = 1, Quantity = buyOrderQuantity };

            Assert.Throws<ArgumentException>(() =>
            {
                _stockService.CreateSellOrder(sellOrderRequest);
            });
        }
        [Fact]
        public void CreateSellOrder_StockSymbolIsNull()
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest() { StockSymbol = null, Price = 1, Quantity = 1 };

            Assert.Throws<ArgumentException>(() =>
            {
                _stockService.CreateSellOrder(sellOrderRequest);
            });
        }
        [Fact]
        public void CreateSellOrder_DateOfOrderIsLessThanYear2000()
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", DateAndTimeOfOrder = Convert.ToDateTime("1999-12-31"), Price = 1, Quantity = 1 };

            Assert.Throws<ArgumentException>(() =>
            {
                _stockService.CreateSellOrder(sellOrderRequest);
            });
        }
        [Fact]
        public void CreateSellOrder_ValidData_ToBeSuccessful()
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", DateAndTimeOfOrder = Convert.ToDateTime("2024-12-31"), Price = 1, Quantity = 1 };

            SellOrderResponse sellOrderResponseFromCreate = _stockService.CreateSellOrder(sellOrderRequest);
            Assert.NotEqual(Guid.Empty, sellOrderResponseFromCreate.SellOrderID);
        }
        #endregion

        #region GetBuyOrders Tests
        [Fact]
        public void GetBuyOrders_IsEmpty()
        {
            List<BuyOrderResponse> buyOrderResponses = _stockService.GetBuyOrders();
            Assert.Empty(buyOrderResponses);
        }
        [Fact]
        public void GetBuyOrders_AddFewBuyOrders() {
            List<BuyOrderRequest> buyOrderRequests = new List<BuyOrderRequest>() { 
            new BuyOrderRequest {StockSymbol = "MSFT", StockName = "Microsoft", Price = 1, Quantity = 1, DateAndTimeOfOrder = DateTime.Parse("2023-01-01 9:00")},
            new BuyOrderRequest {StockSymbol = "MSFT", StockName = "Microsoft", Price = 1, Quantity = 1, DateAndTimeOfOrder = DateTime.Parse("2023-01-01 9:00")}
            };
            List<BuyOrderResponse> buyOrderResponses_from_create = new List<BuyOrderResponse>();
            foreach(BuyOrderRequest temp in buyOrderRequests)
            {
                BuyOrderResponse buyOrderResponse = _stockService.CreateBuyOrder(temp);
                buyOrderResponses_from_create.Add(buyOrderResponse);
            }
            //print person_response_list_from_add
            _output.WriteLine("Expected:");
            foreach (BuyOrderResponse buyorder_fromCreate in buyOrderResponses_from_create)
            {
                _output.WriteLine(buyorder_fromCreate.ToString());
            }

            List<BuyOrderResponse> buyOrderResponses_from_Get = _stockService.GetBuyOrders();

            //print person_response_list_from_add
            _output.WriteLine("Actual:");
            foreach (BuyOrderResponse buyorder_fromAdd in buyOrderResponses_from_Get)
            {
                _output.WriteLine(buyorder_fromAdd.ToString());
            }

            foreach (BuyOrderResponse buyOrderResponse in buyOrderResponses_from_create) {
                Assert.Contains(buyOrderResponse, buyOrderResponses_from_Get);
            }
        }
        #endregion

        #region GetSellOrders Tests
        [Fact]
        public void GetSellOrders_IsEmpty()
        {
            List<SellOrderResponse> sellOrderResponses = _stockService.GetSellOrders();
            Assert.Empty(sellOrderResponses);
        }
        [Fact]
        public void GetSellOrders_AddFewBuyOrders()
        {
            List<SellOrderRequest> sellOrderRequests = new List<SellOrderRequest>() {
            new SellOrderRequest {StockSymbol = "MSFT", StockName = "Microsoft", Price = 1, Quantity = 1, DateAndTimeOfOrder = DateTime.Parse("2023-01-01 9:00")},
            new SellOrderRequest {StockSymbol = "MSFT", StockName = "Microsoft", Price = 1, Quantity = 1, DateAndTimeOfOrder = DateTime.Parse("2023-01-01 9:00")}
            };
            

            List<SellOrderResponse> sellOrder_response_list_from_add = new List<SellOrderResponse>();

            foreach (SellOrderRequest sellOrder_request in sellOrderRequests)
            {
                SellOrderResponse sellOrder_response = _stockService.CreateSellOrder(sellOrder_request);
                sellOrder_response_list_from_add.Add(sellOrder_response);
            }

            List<SellOrderResponse> sellOrders_list_from_get = _stockService.GetSellOrders();

            foreach (SellOrderResponse sellOrder_response_from_add in sellOrder_response_list_from_add)
            {
                Assert.Contains(sellOrder_response_from_add, sellOrders_list_from_get);
            }
        }
        #endregion
    }
}