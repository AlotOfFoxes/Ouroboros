using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MessageLogManager : MonoBehaviour
{
    public List<string> log = new List<string>();
    public TextMeshProUGUI currentMessages;


    public void AddToLog(string message)
    {
        log.Add(message + "\n");
        string newMessages = string.Empty;
        int start = Mathf.Max(0, log.Count - 5);
        for (int i = start; i < log.Count; i++)
        {
            newMessages += log[i];
        }
        currentMessages.text = newMessages;
    }

    public void WelcomingMessage()
    {
        string welcomeMessage = "The air feels stale...\n";
        log.Add(welcomeMessage);
        currentMessages.text = welcomeMessage;
    }
    
}

