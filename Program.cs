using System;
using System.IO;
using System.Text;
using YamlDotNet.RepresentationModel;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

class Program
{
    static void Main()
    {
        // Lê o arquivo YAML
        var yamlContent = File.ReadAllText("apache.yml");

        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        var yamlObject = deserializer.Deserialize<ApacheConfig>(yamlContent);

        // Monta o conteúdo do httpd.conf
        var apache = yamlObject.Apache;

        var conf = new StringBuilder();
        conf.AppendLine($"ServerRoot \"/usr/local/apache2\"");
        conf.AppendLine($"Listen {apache.Listen}");
        conf.AppendLine($"ServerName {apache.ServerName}");
        conf.AppendLine();
        conf.AppendLine($"<VirtualHost *:{apache.Listen}>");
        conf.AppendLine($"    DocumentRoot \"{apache.DocumentRoot}\"");
        conf.AppendLine($"    ServerName {apache.ServerName}");
        conf.AppendLine($"    DirectoryIndex {apache.DirectoryIndex}");
        conf.AppendLine();
        conf.AppendLine($"    <Directory \"{apache.DocumentRoot}\">");

        foreach (var line in apache.Extra)
        {
            conf.AppendLine($"        {line}");
        }

        conf.AppendLine("    </Directory>");
        conf.AppendLine("</VirtualHost>");

        // Salva o arquivo httpd.conf
        File.WriteAllText("httpd.conf", conf.ToString());

        Console.WriteLine("✅ Arquivo httpd.conf gerado com sucesso!");
    }
}

public class ApacheConfig
{
    public Apache Apache { get; set; }
}

public class Apache
{
    public int Listen { get; set; }
    public string ServerName { get; set; }
    public string DocumentRoot { get; set; }
    public string DirectoryIndex { get; set; }
    public string[] Extra { get; set; }
}
