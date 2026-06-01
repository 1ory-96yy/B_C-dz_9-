using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Services
{
    public class BlockChainFileService
    {
        private readonly string _FilePath="blockchain.json";



        
        public void SaveBlockchain(List<Models.Block> chain)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(chain);
            System.IO.File.WriteAllText(_FilePath, json);
        }




        public List<Models.Block> LoadBlockchain()
        {
            if (System.IO.File.Exists(_FilePath))
            {
                var json = System.IO.File.ReadAllText(_FilePath);
                var chain = System.Text.Json.JsonSerializer.Deserialize<List<Models.Block>>(json);
                if (chain != null)
                {
                   return  chain;
                }
            }
            return new List<Models.Block>();
        }



    }
}
