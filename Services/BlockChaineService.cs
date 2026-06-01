using ConsoleApp1.Models;

namespace ConsoleApp1.Services
{
    public class BlockChaineService
    {
        public List<Block> chain { get; set; }

        public List<transaction> pendingTransactions { get; set; }
        public decimal MaxTransactionPerBlock { get; set; } = 5;
        public int miningReward { get; set; } = 50;
        public int Difficulty { get; set; } = 3;
        public int CoinbaseMaturity { get; set; } = 3;
        private readonly HashingService hashingService;
        private readonly int _adjustmentInterval = 5;
        private readonly int _blockGenerationInterval = 10;

        private readonly MiningService _miningService;

        private readonly TransaktionServise _transaktionServise;
        private readonly BlockChainFileService _blockChainFileService;



        public BlockChaineService()
        {
            this._transaktionServise = new TransaktionServise(new WalletService());
            this.chain = new List<Block>();
            this.hashingService = new HashingService();
            this._miningService = new MiningService();
            this.CreateGenesisBlock();
            pendingTransactions = new List<transaction>();
            _blockChainFileService = new BlockChainFileService();

            var loadedChain = _blockChainFileService.LoadBlockchain();
            if (loadedChain.Any())
            {
                this.chain = loadedChain;
            }
        }

        private void CreateGenesisBlock()
        {
            var genesisBlock = new Block(0, new List<transaction>(), "0");
            genesisBlock.hash = this.hashingService.ComputeHash(genesisBlock);
            this.chain.Add(genesisBlock);
        }

        //public void AddBlock(List<transaction> transactions)
        //{
        //    foreach (var transaction in transactions) {
        //        if (!_transaktionServise.ValidateTransaction(transaction).isValid)
        //        {
        //            throw new Exception($"Invalid transaction from {transaction.from} to {transaction.to} for amount {transaction.amount}");
        //        }
        //    }
        //    var previousBlock = this.chain.Last();
        //    var newBlock = new Block(previousBlock.index + 1, transactions, previousBlock.hash);
        //    newBlock.Difficulty = this.Difficulty;
        //    _miningService.MineBlock(newBlock, Difficulty);

        //    this.chain.Add(newBlock);
        //    if (newBlock.index % _adjustmentInterval == 0)
        //    {
        //        AdjustDifficulty();
        //    }
        //}
        public void MinePendingTransactions(string minerAddress)
        {
            var previousBlock = this.chain.Last(); 
            var tx = pendingTransactions.OrderByDescending(t => t.fee).Take((int)MaxTransactionPerBlock).ToList();
            var rewardTransaction = new transaction("coinbase", minerAddress, miningReward+tx.Sum(t => t.fee), 0);
            tx.Add(rewardTransaction);

           
            var newBlock = new Block(previousBlock.index + 1, tx, previousBlock.hash);
            newBlock.Difficulty = this.Difficulty;
            _miningService.MineBlock(newBlock, Difficulty);
            chain.Add(newBlock);
            _blockChainFileService.SaveBlockchain(chain);

            foreach(var transaction in tx)
            {
                pendingTransactions.Remove(transaction);
            }


            if (newBlock.index % _adjustmentInterval == 0)
            {
                AdjustDifficulty();
            }
        }


        public void AddTransaction(transaction transaction)
        {
            if (!_transaktionServise.ValidateTransaction(transaction).isValid)
            {
                throw new Exception($"Invalid transaction from {transaction.from} to {transaction.to} for amount {transaction.amount}");
            }
            
            if (transaction.from != "coinbase")
            {
                decimal senderBalance = GetPendingBalance(transaction.from);
                if (senderBalance < transaction.amount + transaction.fee)
                {
                    throw new Exception($"Insufficient balance for transaction from {transaction.from} to {transaction.to}");
                }
            }
            pendingTransactions.Add(transaction);
        }


        private void AdjustDifficulty()
        {
            var recentBlocks = this.chain.Where(b => b.index > 0).TakeLast(_adjustmentInterval).ToList();
            if (recentBlocks.Count == 0)
                return;
            double averageMiningTime = recentBlocks.Average(x => (x.timestamp - this.chain[x.index - 1].timestamp).TotalSeconds);
            if (averageMiningTime < _blockGenerationInterval / 2)
            {
                Difficulty++;
            }
            else if (averageMiningTime > _blockGenerationInterval * 2 && Difficulty > 1)
            {
                Difficulty = Math.Max(1, Difficulty - 1);
            }
        }
        public decimal GetBalance(string address)
        {
            decimal balance = 0;
            foreach (var block in this.chain)
            {
                foreach (var transaction in block.transactions)
                {
                    if (transaction.from == address)
                    {
                        balance -= (transaction.amount + transaction.fee);
                    }
                    if (transaction.to == address)
                    {
                        if (transaction.from == "coinbase")
                        {
                            var confirmations = this.chain.Count - block.index;
                            if (confirmations >= CoinbaseMaturity)
                            {
                                balance += transaction.amount;
                            }
                        }
                        else
                        {
                            balance += transaction.amount;
                        }
                    }
                }
            }
            return balance;
        }
        public decimal GetPendingBalance(string address)
        {
            decimal pendingbalance = 0;
            foreach (var transaction in pendingTransactions)
            {
                if (transaction.from == address)
                {
                    pendingbalance -= (transaction.amount + transaction.fee);
                }
                if (transaction.to == address)
                {
                    pendingbalance += transaction.amount;
                }
            }
            return pendingbalance + GetBalance(address);
        }
        public bool IsChainValid()
        {
            for (int i = 1; i < this.chain.Count; i++)
            {
                var currentBlock = this.chain[i];
                var previousBlock = this.chain[i - 1];
                if (currentBlock.hash != this.hashingService.ComputeHash(currentBlock))
                    return false;
                if (currentBlock.previousHash != previousBlock.hash)
                    return false;
                if (!currentBlock.hash.StartsWith(new string('0', currentBlock.Difficulty)))
                    return false;
            }
            return true;
        }
    }
}
