
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

// Get Configurations from user secrets
IConfigurationRoot configuration = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

var credentials = new ApiKeyCredential(configuration["GitHubModels:Token"] ?? throw new Exception("Invalid Token"));

var options = new OpenAIClientOptions()
{
    Endpoint = new Uri("https://models.github.ai/inference")
};
const string MODEL_NAME = "openai/gpt-4o-mini";

IChatClient chatClient = new OpenAIClient(credentials,options).GetChatClient(MODEL_NAME).AsIChatClient();

ChatResponse response = await chatClient.GetResponseAsync("Hi Who are your? Who is your owner");

Console.WriteLine(response.Text);