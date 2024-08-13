using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;

namespace FallGuysServer.MessageIdProtocolGenerator;

public class Program
{
    private const string Namespace = "FallGuysServer.GeneratedProtocol";
    private const string FileTemplate = "{0} namespace " + Namespace + "; public static class Headers {{ private static readonly Dictionary<int, Type> HeaderToType = new() {{ {1} }}; public static Type GetHeaderType(int i) => HeaderToType.ContainsKey(i) ? HeaderToType[i] : typeof(Message); }}";
    private const string PairFormat = "{{ {0},typeof({1}) }},";
    private const string UsingTemplate = "using {0};\n";
    
    private static void Main(string[] args)
    {
        if (args.Length < 1 || !File.Exists(args[0]) || !Directory.Exists(args[1]))
        {
            Console.Error.WriteLine("Make sure that arg1 is a file that exists and arg2 is a folder\"");
            Environment.Exit(0);
        }

        string[] fileLines = File.ReadAllLines(args[0]);

        if (fileLines.Length < 1 || !fileLines[0].Trim(' ').StartsWith("private static Message Read"))
        {
            Console.Error.WriteLine("Make sure the file is the full contents of ClientGeneratedProtoSerializer.Read(Message, ProtoReader) : Message.");
            Environment.Exit(0);
        }
        
        string dictContent = string.Empty;
        int currentHeaderId = -1;
        List<string> typesToImport = ["Message`1", "Result`1", "Dictionary`2", "Type", "Enum"];
        
        foreach (string line in fileLines)
        {
            string trimmed = line.Trim();
            
            if (trimmed.StartsWith("case") && trimmed.EndsWith(":"))
            {
                currentHeaderId = int.Parse(trimmed[5..^1]); // trims `case ` and last `:`
            }
            
            if (trimmed.StartsWith("if (P_0 != null && !(P_0 is ") && trimmed.EndsWith("))"))
            {
                string currentTypeString = trimmed[28..^2];
                dictContent += string.Format(PairFormat, currentHeaderId, currentTypeString);
                
                if (currentTypeString.StartsWith("Message<") && currentTypeString.EndsWith(">"))
                {
                    typesToImport.Add(currentTypeString[8..^1]);
                }
                else if (currentTypeString.StartsWith("Result<") && currentTypeString.EndsWith(">"))
                {
                    typesToImport.Add(currentTypeString[7..^1]);
                }
            }
        }

        string usingContent = string.Empty;
        List<string> namespacesImported = new();
        List<string> assemblies = Directory.GetFiles(args[1], "*.dll").ToList();
        PathAssemblyResolver resolver = new(assemblies);
        using MetadataLoadContext context = new(resolver);
        List<MetadataReference> assemblyReferences = [];

        foreach (string assemblyPath in assemblies)
        {
            Assembly assembly = context.LoadFromAssemblyPath(assemblyPath);
            assemblyReferences.Add(MetadataReference.CreateFromFile(assemblyPath));
            
            foreach (Type type in assembly.GetTypes())
            {
                if (!typesToImport.Contains(type.Name) || type.Namespace == null || namespacesImported.Contains(type.Namespace))
                {
                    continue;
                }

                namespacesImported.Add(type.Namespace);
                usingContent += string.Format(UsingTemplate, type.Namespace);
            }
        }
        
        string file = string.Format(FileTemplate, usingContent, dictContent);
        SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(file);
        CSharpCompilation compilation = CSharpCompilation.Create($"{Namespace}", [syntaxTree], assemblyReferences, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        using MemoryStream dllStream = new();
        using MemoryStream pdbStream = new();
        
        EmitResult emitResult = compilation.Emit(dllStream, pdbStream);
        if (!emitResult.Success)
        {
            Console.Error.WriteLine($"Compile failure: {string.Join("\n", emitResult.Diagnostics)}");
            Environment.Exit(0);
        }

        using (FileStream dllOutStream = new(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{Namespace}.dll"), FileMode.OpenOrCreate, FileAccess.ReadWrite))
        {
            dllStream.WriteTo(dllOutStream);
        }

        using (FileStream pdbOutStream = new(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{Namespace}.pdb"), FileMode.OpenOrCreate, FileAccess.ReadWrite))
        {
            pdbStream.WriteTo(pdbOutStream);
        }
        
        Console.WriteLine("Success!");
    }
}
