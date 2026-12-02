using ProjectBike.ServiceAbstractions;
using System;
using Xunit;

namespace ProjectBike.Test
{
    public class ClientServiceTests : IClassFixture<InMemoryServicesFixture>
    {
        private readonly IClientService _clientSvc;
        public ClientServiceTests(InMemoryServicesFixture fx)
        {
            _clientSvc = fx.ClientService;
        }

        [Fact]
        public void CreateClient_ShouldAddClient()
        {
            var lastName = "Testowy" + Guid.NewGuid();
            var id = _clientSvc.CreateClient("Jan", lastName, 25, 180, 80, "Kwiatowa", "1", "Warszawa", "Mazowieckie", "00-001", "Polska");
            var client = _clientSvc.Get(id);

            Assert.NotEqual(0, id);
            Assert.NotNull(client);
            Assert.Equal(lastName, client!.Lastname);
        }

        [Fact]
        public void UpdateClientInfo_ShouldUpdateData()
        {
            var id = _clientSvc.CreateClient("Anna", "Zmiana", 30, 160, 50, "Długa", "5", "Kraków", "Małopolskie", "30-001", "Polska");

            _clientSvc.UpdateClient(id, "Anna", "NowaNazwa", 31, 160, 50, "Nowa", "10", "Gdańsk", "Pomorskie", "80-001", "Polska");

            var client = _clientSvc.Get(id);
            Assert.Equal("NowaNazwa", client!.Lastname);
        }

        [Fact]
        public void DeleteClient_ShouldRemoveClient()
        {
            var id = _clientSvc.CreateClient("Marek", "Usuwany", 40, 170, 70, "Polna", "2", "Poznań", "Wielkopolskie", "60-001", "Polska");
            var result = _clientSvc.DeleteClient(id);
            var clientAfter = _clientSvc.Get(id);

            Assert.True(result);
            Assert.Null(clientAfter);
        }
    }
}