using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    [BindProperty]
    public string UserMessage { get; set; }

    public string CharacterReply { get; set; }



    public void OnPost()
    {
        if (string.IsNullOrWhiteSpace(UserMessage))
        {
            CharacterReply = "Say something.";
        }
        else if (UserMessage.ToLower().Contains("hello"))
        {
            CharacterReply = "Hello to you too.";
        }
        else
        {
            CharacterReply = "I don't understand that yet.";
        }
    }
}