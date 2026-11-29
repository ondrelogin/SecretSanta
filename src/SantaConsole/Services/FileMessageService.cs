using System;
using System.Collections.Generic;
using System.Text;
using SantaConsole.Models;

namespace SantaConsole.Services;

public class FileMessageService : IMessagingService
{
    private Dictionary<string, StringBuilder> _messagesByFamilyGroup = new(StringComparer.CurrentCultureIgnoreCase);

    public string GiftExchangeName { get; set; } = "";

    public void SendMessages(List<Assignment> assignments)
    {
        _messagesByFamilyGroup.Clear();
        foreach (var assignment in assignments)
        {
            StringBuilder builder;
            if (!_messagesByFamilyGroup.ContainsKey(assignment.Giver.FamilyGroupIdentifier))
            {
                builder = new StringBuilder();
                builder.AppendLine($"Gift Assignments for {assignment.Giver.FamilyGroupIdentifier}");
                _messagesByFamilyGroup.Add(assignment.Giver.FamilyGroupIdentifier, builder);
            }
            else
            {
                builder = _messagesByFamilyGroup[assignment.Giver.FamilyGroupIdentifier];
            }

            builder.AppendLine($"- {assignment.Giver.Name} will give to {assignment.Receiver}");
        }

        // save the assignements
        foreach (var kvp in _messagesByFamilyGroup)
        {
            var group = kvp.Key;
            var message = kvp.Value.ToString();

            var path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var fileName = $"{this.GiftExchangeName}-{group}.txt";
            string fullFilePath = System.IO.Path.Combine(path, fileName);
            System.IO.File.WriteAllText(fullFilePath, message);
        }
    }
}
