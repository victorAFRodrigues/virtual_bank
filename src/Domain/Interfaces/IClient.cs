namespace VirtualBank.Interfaces
{
    public interface IClient
    {
        public string Cpf { get; set; }
        public string Password { get; set; }
        public decimal Balance { get; set; }
    }

}