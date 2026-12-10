using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InteriorDialogueOption
{
    public string optionLabel;
    [TextArea(2, 4)] public string[] responseLines;
    public bool closesConversation;
    public string sceneToLoad;
}

[Serializable]
public class InteriorHotspotData
{
    public string id;
    public string displayName;
    public string roomId;
    public Sprite portraitSprite;
    [TextArea(2, 3)] public string greetingLine;
    public List<InteriorDialogueOption> options = new List<InteriorDialogueOption>();
}

[Serializable]
public class InteriorRoomData
{
    public string roomId;
    public string roomName;
    [TextArea(1, 3)] public string ambientDescription;
    public Sprite backgroundSprite;
}
