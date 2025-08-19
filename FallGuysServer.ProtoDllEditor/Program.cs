using ProtoBuf;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace FallGuysServer.ProtoDllEditor;

public class Program
{
    private static string[] s_excludeTypes = ["Message`1"];
    
    private static void Main(string[] args)
    {
        if (args.Length < 2 || !Directory.Exists(args[0]) || !Directory.Exists(args[1]))
        {
            Console.Error.WriteLine("Make sure arg1 is a folder that contains the protocol protobuf DLLs and arg2 is a folder.");
            Environment.Exit(0);
        }

        DefaultAssemblyResolver resolver = new();
        resolver.AddSearchDirectory(args[0]);
        
        AssemblyDefinition systemAssembly = AssemblyDefinition.ReadAssembly(Path.Combine(args[0], "mscorlib.dll"), new ReaderParameters { AssemblyResolver = resolver });
        TypeDefinition objectType = systemAssembly.MainModule.Types.FirstOrDefault(x => x.Name == nameof(Object)) ?? throw new Exception("Couldn't find object");
        
        MethodAttributes constructorAttributes = MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName; // no idea but ctors have it in ilspy
        
        foreach (string assemblyPath in Directory.GetFiles(args[0], "*.dll"))
        {
            if (assemblyPath.EndsWith("mscorlib.dll"))
            {
                continue;
            }
            
            bool editedAssembly = false;
            AssemblyDefinition assembly;
            
            try
            {
                assembly = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters { AssemblyResolver = resolver, ReadWrite = true } );
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.ToString());
                continue;
            }

            foreach (TypeDefinition type in assembly.MainModule.Types)
            {
                if (type.CustomAttributes.FirstOrDefault(attr => attr.AttributeType.FullName == typeof(ProtoContractAttribute).FullName) == null)
                {
                    continue;
                }

                if (type.IsEnum)
                {
                    Console.WriteLine($"Type {type} is enum - skipping!");
                    continue;
                }

                if (s_excludeTypes.Contains(type.Name))
                {
                    Console.WriteLine($"Skipped type from exclusion: {type.Name}");
                    continue;
                }
                
                Dictionary<int, IMemberDefinition> protoMembers = new();

                foreach (IMemberDefinition member in type.Fields.Concat<IMemberDefinition>(type.Properties))
                {
                    CustomAttribute? protoMemberAttribute = member.CustomAttributes.FirstOrDefault(attr => attr.AttributeType.FullName == typeof(ProtoMemberAttribute).FullName);
                    if (protoMemberAttribute == null)
                    {
                        continue;
                    }

                    int? tag = protoMemberAttribute.ConstructorArguments[0].Value as int?;
                    if (tag == null)
                    {
                        throw new Exception("Tag error");
                    }

                    protoMembers.Add(tag.Value, member);
                }

                bool hasZeroMembers = protoMembers.Count == 0;
                if (hasZeroMembers && type.Methods.Any(method => method.Name == ".ctor"))
                {
                    Console.WriteLine($"Skipped {type.Name} - empty and ctor exists!");
                    continue;
                }

                if (type.Methods.FirstOrDefault(method => method.Name == ".ctor")?.Parameters.Count != 0)
                {
                    Console.WriteLine($"Adding paramless to {type.Name}");
                    MethodDefinition noParamConstructor = new(".ctor", constructorAttributes, assembly.MainModule.TypeSystem.Void);
                    noParamConstructor.Body = new MethodBody(noParamConstructor);
                    noParamConstructor.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
                    type.Methods.Add(noParamConstructor);
                }

                MethodDefinition constructor = new(".ctor", constructorAttributes, assembly.MainModule.TypeSystem.Void);
                constructor.Body = new MethodBody(constructor);
                
                IEnumerable<IMemberDefinition> members = protoMembers.OrderBy(kvp => kvp.Key).Select(kvp => kvp.Value);
                foreach (IMemberDefinition member in members)
                {
                    TypeReference memberType;
                    Instruction setValueInstruction;
                    
                    if (member is FieldDefinition field)
                    {
                        memberType = field.FieldType;
                        setValueInstruction = Instruction.Create(OpCodes.Stfld, field);
                    }
                    else if (member is PropertyDefinition property)
                    {
                        memberType = property.PropertyType;
                        setValueInstruction = Instruction.Create(OpCodes.Callvirt, property.SetMethod);
                    }
                    else
                    {
                        throw new Exception("Member not field or property");
                    }
                    
                    string camelCaseName = char.ToLowerInvariant(member.Name[0]) + member.Name[1..];
                    ParameterDefinition param = new(camelCaseName, ParameterAttributes.None, memberType);
                    constructor.Parameters.Add(param);
                    constructor.Body.Instructions.Add(Instruction.Create(OpCodes.Ldarg_0)); //load self
                    constructor.Body.Instructions.Add(Instruction.Create(OpCodes.Ldarg_S, param)); // loads param
                    constructor.Body.Instructions.Add(setValueInstruction);
                }

                if (hasZeroMembers)
                {
                    constructor.Body.Instructions.Add(Instruction.Create(OpCodes.Ldarg_0));
                    MethodDefinition objectCtor = type.Module.ImportReference(objectType).Resolve().Methods.FirstOrDefault(method => method.Name == ".ctor") ?? throw new Exception("Didn't find object .ctor");
                    constructor.Body.Instructions.Add(Instruction.Create(OpCodes.Call, type.Module.ImportReference(objectCtor)));
                }
                
                constructor.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
                type.Methods.Add(constructor);
                Console.WriteLine($"Added ctor {constructor} to type {type.Name}");
                editedAssembly = true;
            }

            if (!editedAssembly)
            {
                continue;
            }
            
            using FileStream output = File.Open(Path.Combine(args[1], assembly.Name.Name + ".dll"), FileMode.Create);
            assembly.Write(output);
            Console.WriteLine($"Wrote to {output.Name}");
        }
    }
}
