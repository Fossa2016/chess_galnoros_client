using System.ComponentModel;
using UnityEngine;

// Класс констант (Const)

public class C
{
    public static class Scenes
    {
        public static string MainMenu = "MainMenu";
        public static string RoomsScene = "RoomsScene";
        public static string ClassicChess = "ClassicChess";
        public static string GalnorosChess = "GalnorosChess";
    }
    
    public static class NumValues
    {
        public static float StringPieceYOffset = 0.55f;
        public static float PickedUpPieceYOffset = 0.5f;
    }

    public static class NotificationsKeys
    {
        public const string AccountCreated = "AccountCreated";
        public const string UnexpectedErrorWhileAccountCreating = "UnexpectedErrorWhileAccountCreating";
        public const string AccountWasntCreated = "AccountWasntCreated";
        public const string AccountAlreadyExist = "AccountAlreadyExist";
        public const string InvalidPassword = "InvalidPassword";
        public const string UserNotFound = "UserNotFound";
        public const string NoServerDestination = "NoServerDestination";
        public const string LoginSuccess = "LoginSuccess";
        public const string LoginFailure = "LoginFailure";
        public const string ServerConnectSuccess = "ServerConnectSuccess";
        public const string AllDataFieldsShouldBeFilled = "AllDataFieldsShouldBeFilled";
        public const string WaitingForEnemy = "WaitingForEnemy";
        public const string GameStarted = "GameStarted";
        public const string UnknownMessage = "UnknownMessage";
        public const string YouHaveWon = "YouHaveWon";
        public const string Draw = "Draw";
        public const string YouWasDefeated = "YouWasDefeated";
        public const string EnemyHaveCouldntJoin = "EnemyHaveCouldntJoin";
        public const string YouResigned = "YouResigned";
        public const string YouRunAway = "YouRunAway";
        public const string EnemyResigned = "EnemyResigned";
        public const string EnemyRunAway = "EnemyRunAway";
        public const string DrawRequestSend = "DrawRequestSend";
        public const string Check = "Check";
        public const string YourDrawRequestWasRefused = "YourDrawRequestWasRefused";
        public const string YourDrawRequestWasAgreed = "YourDrawRequestWasAgreed";
        public const string EnemyLostConnectionToServer = "EnemyLostConnectionToServer";
    }

    public static class LocKeys
    {
        public const string MeinMenu = "MeinMenu";
    }

    public static class Sounds
    {
        public const string ButtonClick = "ButtonClick";
        public const string PieceMoved = "PieceMoved";
        public const string PiecePickedUp = "PiecePickedUp";
        public const string DoorOpened = "DoorOpened";
        public const string PieceCapture = "PieceCapture";
        public const string Check = "Check";
        public const string VictoryTheme = "VictoryTheme";
        public const string DefeatTheme = "DefeatTheme";
        public const string DrawTheme = "DrawTheme";
        public const string GameStart = "GameStart";
        public const string JoinRoom = "JoinRoom";
        public const string TestSoundVolume = "TestSoundVolume";
        public const string PressToggleCustom = "PressToggleCustom";
        public const string PressNavigationToggle = "PressNavigationToggle";
    }
     
    public static class Music
    {
        public const string InitialMusic = "TerranTheme";
        public const string ShieldGenerator = "ShieldGenerator";
        public const string GameOfThrones = "GameOfThrones";
        public const string StellarisEndOfGalaxy = "StellarisEndOfGalaxy";
        public const string StellarisInSearchOfLife = "StellarisInSearchOfLife";
        public const string StellarisFasterThanLight = "StellarisFasterThanLight";
    }

    public static class Paths
    {
        public const string PathSounds = "Audio/Sounds";
        public const string PathMusic = "Audio/Music";
    }
}
