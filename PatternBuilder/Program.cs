using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Security.Cryptography;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        string inputFile = "input.txt";
        string outputFile = "output.json";

        string[] allLines = File.ReadAllLines(inputFile);

        Article article = new ArticleBuilder()
            .SetTitle(allLines[0])
            .SetAuthor(allLines[1])
            .SetHashCode(allLines[allLines.Length - 1])
            .SetText(string.Join("\n", allLines, 2, allLines.Length - 3))
            .GetArticle();

        article.WriteArticleInJSON(outputFile);
    }
}

public class Article
{
    public string title;
    public string author;
    public string hashCode;
    public string text;
    public bool isValidated;

    public void ShowArticle()
    {
        Console.WriteLine(title + "\n");
        Console.WriteLine(author + "\n");
        Console.WriteLine(hashCode + "\n");
        Console.WriteLine(text + "\n");
    }
    public void WriteArticleInJSON(string fileName)
    {
        var data = new { Title =  title, Author = author, HashCode = hashCode, Text = text};

        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
            WriteIndented = true
        });

        File.WriteAllText(fileName, json);

        Console.WriteLine($"Succesfully writen in file {fileName}");
    }
}

public class ArticleBuilder
{
    private Article article = new();

    public ArticleBuilder SetTitle(string title)
    {
        article.title = title;
        return this;
    }

    public ArticleBuilder SetAuthor(string author)
    {
        article.author = author;
        return this;
    }

    public ArticleBuilder SetHashCode(string hashCode)
    {
        article.hashCode = hashCode;
        return this;
    }
    
    public ArticleBuilder SetText(string text)
    {
        article.text = text;
        return this;
    }

    public Article GetArticle()
    {
        article.isValidated = ValidateHash();
        if (!article.isValidated)
        {
            Console.WriteLine("Hash-code is invalid"); 
        }
        return article;
    }

    private bool ValidateHash()
    {
        string calculatedHash = CalculateSHA256(article.text);

        //Console.WriteLine(calculatedHash);
        return string.Equals(calculatedHash, article.hashCode, StringComparison.OrdinalIgnoreCase);
    }

    private string CalculateSHA256(string text)
    {
        using SHA256 sha256 = SHA256.Create();
        byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(text));
        return BitConverter.ToString(bytes).Replace("-", "").ToLower();
    }

}



