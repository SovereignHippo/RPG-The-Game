using UnityEngine;

public class DataManager : MonoBehaviour
{

    public static DataManager instance;

    public static Attributes attributes = new Attributes();
    public static KeyCodes keyCodes = new KeyCodes();
    public static Colors colors = new Colors();
    public static Effects effects = new Effects();
    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    public class Attributes 
    {
        public int IsAGirl = 1;
    }

    public class KeyCodes 
    {
        public KeyCode ButtonA = KeyCode.E;
        public KeyCode ButtonAAlt = KeyCode.E;
        public KeyCode ButtonB = KeyCode.R;
        public KeyCode ButtonBAlt = KeyCode.R;
        public KeyCode ButtonRight = KeyCode.D;
        public KeyCode ButtonRightAlt = KeyCode.D;
        public KeyCode ButtonLeft = KeyCode.A;
        public KeyCode ButtonLeftAlt = KeyCode.A;
        public KeyCode ButtonDown = KeyCode.S;
        public KeyCode ButtonDownAlt = KeyCode.S;
        public KeyCode ButtonUp = KeyCode.W;
        public KeyCode ButtonUpAlt = KeyCode.W;
    }

    public class Colors
    {
        public TextColors textColors = new TextColors();
        public class TextColors 
        {
            public Color Base = Color.black;
            public Color HighlightMain = Color.blue;
            public Color HighlightSecoundary = Color.magenta;
        }

    }

    public class Effects 
    {
        public class Effect
        {
            public string Name;
            public string Description;
            public int ID;
        }


        public Effect Strength = new Effect() { Name = "Strength", Description = "Doubles your attack", ID = 1 };
        public Effect Weakness = new Effect() { Name = "Weakness", Description = "You get weak", ID = 2 };
        public Effect Defense = new Effect() { Name = "Defense", Description = "Take half damage", ID = 3 };
        public Effect Vulnerable = new Effect() { Name = "Vulnerable", Description = "Take double damage", ID = 4 };


    }






}
