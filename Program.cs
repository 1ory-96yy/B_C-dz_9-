using ConsoleApp1.Models;
using ConsoleApp1.Services;
namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var blocckChain = new BlockChaineService();
            var displayService = new BlockChainDisplayService();
            var transactionService = new TransaktionServise(new WalletService());
            var program = new Program();

            var AliceWallet = new WalletService().CreateWallet("Alice");
            var BobWallet = new WalletService().CreateWallet("Bob");

            while (true)
            {
                Console.WriteLine($"Bob wallet {BobWallet.address}");
                Console.WriteLine($"Alice wallet {AliceWallet.address}");
                Console.WriteLine("1. Create Transaction");
                Console.WriteLine("2. Mine Pending Transactions");
                Console.WriteLine("3. Display Blockchain");
                Console.WriteLine($"4.Bob's Balance");
                Console.WriteLine($"5 .Alice's Balance");
                Console.WriteLine("4. Exit");
                var choice = Console.ReadLine();
                Console.Clear();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Enter Fee:");
                        var feeInput = Console.ReadLine();
                        blocckChain.AddTransaction(transactionService.CreateTransaction(BobWallet, AliceWallet.address, 10, decimal.Parse(feeInput)));
                        break;
                    case "2":
                        blocckChain.MinePendingTransactions(BobWallet.address);
                        break;
                    case "3":
                        displayService.printChain(blocckChain.chain);
                        displayService.printChainValidity(blocckChain.IsChainValid());
                        break;
                    case "4":
                        Console.WriteLine($"Bob`s balance: {blocckChain.GetPendingBalance(BobWallet.address)}");
                        break;
                    case "5":
                        Console.WriteLine($"Alice`s balance: {blocckChain.GetPendingBalance(AliceWallet.address)}");
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        
    }
}
