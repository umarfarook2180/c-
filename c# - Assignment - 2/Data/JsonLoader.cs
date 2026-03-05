using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ECommerceCart.Models;

namespace ECommerceCart.Data
{
    public static class JsonLoader
    {
        public static Dictionary<int, Product> LoadCatalog(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Catalog file not found at {path}");

            var json = File.ReadAllText(path);
            var products = JsonSerializer.Deserialize<List<Product>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<Product>();

            // key by Id for fast lookups
            return products.ToDictionary(p => p.Id, p => p);
        }

        public static void SaveCatalog(string path, IDictionary<int, Product> catalog)
        {
            var list = catalog.Values.OrderBy(p => p.Id).ToList();
            var json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }
    }
}
