using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

public class ChatbotBase : ComponentBase
{
    [Inject] protected HttpClient Http { get; set; }

    protected class ChatMessage
    {
        public string Sender { get; set; }
        public string Text { get; set; }
    }

    protected class ChatNode
    {
        public string Question { get; set; } = "";
        public string Answer { get; set; } = "";
        public List<ChatNode> NextOptions { get; set; } = new();
    }

    protected List<ChatMessage> Messages = new();
    protected List<ChatNode> CurrentOptions = new();
    protected ChatNode CurrentNode;

    protected override async Task OnInitializedAsync()
    {
        var root = await Http.GetFromJsonAsync<ChatNode>("data/chatflow.json");
        if (root != null)
        {
            CurrentNode = root;
            Messages.Add(new ChatMessage { Sender = "Bot", Text = root.Answer });
            CurrentOptions = root.NextOptions;
        }
    }

    protected void SelectOption(ChatNode selected)
    {
        Messages.Add(new ChatMessage { Sender = "You", Text = selected.Question });
        Messages.Add(new ChatMessage { Sender = "Bot", Text = selected.Answer });

        CurrentNode = selected;
        CurrentOptions = selected.NextOptions;
    }
}
