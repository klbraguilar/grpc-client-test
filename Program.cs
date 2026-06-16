using Grpc.Net.Client;
using grpc_client;

var channel = GrpcChannel.ForAddress("http://localhost:5175");

var webDevClient = new WebDev.WebDevClient(channel);

var webDevReply = webDevClient.CreateProject(new Project { Name = "Update website", Id = 5 });
Console.WriteLine(webDevReply.Msg);
