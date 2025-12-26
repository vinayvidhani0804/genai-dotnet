using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
//using OpenAI.Chat;
using System.ClientModel;
using System.Text.Json.Serialization;

public class Help
{


    public async Task SampleMethodAsync()
    {
        // get credentials from user secrets
        IConfigurationRoot config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

        var credential = new ApiKeyCredential(config["GitHubModels:Token"] ?? throw new InvalidOperationException("Missing configuration: GitHubModels:Token."));
        var options = new OpenAIClientOptions()
        {
            Endpoint = new Uri("https://models.github.ai/inference")
        };

        // create a chat client
        IChatClient client =
            new OpenAIClient(credential, options).GetChatClient("openai/gpt-5-mini").AsIChatClient();

        

        //// send prompt and get response
        string prompt = "What is AI ? explain max 20 word";
        Console.WriteLine($"user >>> {prompt}");

        ChatResponse response = await client.GetResponseAsync(prompt);

        Console.WriteLine($"assistant >>> {response}");
        Console.WriteLine($"Tokens used: in={response.Usage?.InputTokenCount}, out={response.Usage?.OutputTokenCount}");


            }
}