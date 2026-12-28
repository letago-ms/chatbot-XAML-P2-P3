using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace chatbot_wpf.Services
{
    public class ResponseManager
    {
        private Random _random;
        private Dictionary<string, List<string>> _responsePools;

        public ResponseManager()
        {
            _random = new Random();
            _responsePools = LoadKnowledgeBase();
        }

        private Dictionary<string, List<string>> LoadKnowledgeBase()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "KnowledgeBase.json");
            if (!File.Exists(path))
                return new Dictionary<string, List<string>>();

            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, List<string>>>(File.ReadAllText(path))
                    ?? new Dictionary<string, List<string>>();
            }
            catch (JsonException)
            {
                return new Dictionary<string, List<string>>();
            }
        }

        public string GetRandomResponse(string topic)
        {
            if (_responsePools.ContainsKey(topic) && _responsePools[topic].Count > 0)
            {
                int index = _random.Next(_responsePools[topic].Count);
                return _responsePools[topic][index];
            }
            return null;
        }
    }
}