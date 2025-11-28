using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Note
{
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime Date { get; set; } // new property for the date

    public string Preview
    {
        get
        {
            string shortContent = string.IsNullOrEmpty(Content) ? "" :
                (Content.Length > 20 ? Content.Substring(0, 20) + "..." : Content);

            string titlePart = string.IsNullOrEmpty(Title) ? "(no title)" : Title;
            return $"{titlePart} - {shortContent} ({Date:yyyy-MM-dd})"; // show date in preview
        }
    }
}