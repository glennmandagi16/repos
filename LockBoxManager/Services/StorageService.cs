using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using LockBoxManager.Models;

namespace LockBoxManager.Services
{
    public class StorageService
    {
        private readonly string _filePath;

        public StorageService()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string folder = Path.Combine(appData, "LockBoxManager");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            _filePath = Path.Combine(folder, "data.lbx");
        }

        public bool DataExists => File.Exists(_filePath);

        public void SaveData(LockBoxData data, string masterPassword)
        {
            if (string.IsNullOrEmpty(data.Salt)) data.Salt = SecurityService.GenerateSalt();

            string json;
            using (var ms = new MemoryStream())
            {
                var serializer = new DataContractJsonSerializer(typeof(LockBoxData));
                serializer.WriteObject(ms, data);
                json = Encoding.UTF8.GetString(ms.ToArray());
            }

            string encrypted = SecurityService.Encrypt(json, masterPassword, data.Salt);
            // Prefix with salt for easier retrieval
            File.WriteAllText(_filePath, data.Salt + ":" + encrypted);
        }

        public LockBoxData LoadData(string masterPassword)
        {
            if (!File.Exists(_filePath)) return new LockBoxData();

            string content = File.ReadAllText(_filePath);
            int colonIndex = content.IndexOf(':');
            if (colonIndex == -1) return null;

            string salt = content.Substring(0, colonIndex);
            string encrypted = content.Substring(colonIndex + 1);

            string json = SecurityService.Decrypt(encrypted, masterPassword, salt);
            if (json == null) return null;

            using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                var serializer = new DataContractJsonSerializer(typeof(LockBoxData));
                return (LockBoxData)serializer.ReadObject(ms);
            }
        }
    }
}
