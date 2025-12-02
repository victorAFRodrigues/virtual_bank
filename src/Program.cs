using VirtualBank.Services;
using VirtualBank.Models;

namespace VirtualBank
{
    class Program
    {
        private readonly DbService _db = new DbService();
        public void Run()
        {   
            
        }

        static void Main()
        {
            new Program().Run();
        }

    }
}
