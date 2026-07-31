using System;
using System.Collections.Generic;
using System.IO;
using Datalogics.PDFL;

namespace PdfPageManager.Services
{
    public class PdfDocumentCache : IPdfDocumentCache
    {
        private readonly Dictionary<string, Document> _openDocuments = new(StringComparer.OrdinalIgnoreCase);

        public Document GetOrOpen(string filePath)
        {
            var fullPath = System.IO.Path.GetFullPath(filePath);
            if (_openDocuments.TryGetValue(fullPath, out var existing)) return existing;

            var document = new Document(fullPath);
            _openDocuments[fullPath] = document;
            return document;
        }

        public bool IsOpen(string filePath) => _openDocuments.ContainsKey(System.IO.Path.GetFullPath(filePath));

        public void Close(string filePath)
        {
            var fullPath = System.IO.Path.GetFullPath(filePath);
            if (!_openDocuments.TryGetValue(fullPath, out var document)) return;

            document.Dispose(); // releases the file lock on filePath
            _openDocuments.Remove(fullPath);
        }

        public void CloseAll()
        {
            foreach (var document in _openDocuments.Values)
                document.Dispose();
            _openDocuments.Clear();
        }

        public void Dispose() => CloseAll();
    }
}
