using System;

public class KillTrackerMod : IMod
{
public string ModName => "Kill Tracker";
public string ModVersion => "1.1";

private int sessionKills = 0;
private int totalDamageTaken = 0;

public void OnModLoaded()
{
Console.WriteLine("[Kill Tracker] Mod loaded! Tracking your kills and damage.");
}

public void OnAttackStart(string victim)
{
Console.WriteLine($"[Kill Tracker] Attacking {victim}...");
}

public void OnAttackEnd(string victim, bool killed)
{
if (killed)
{
Console.WriteLine($"[Kill Tracker] {victim} eliminated!");
}
}

public void OnKill(int newKillCount)
{
sessionKills++;
Console.WriteLine($"[Kill Tracker] Session kills: {sessionKills} | Total kills: {newKillCount}");
if (newKillCount % 10 == 0)
{
Console.WriteLine($"[Kill Tracker] MILESTONE! You've reached {newKillCount} kills!");
}
}

public void OnDamageTaken(int damage, int newHealth)
{
totalDamageTaken += damage;
Console.WriteLine($"Total damage taken this session: {totalDamageTaken}");
}

public void OnCashGained(int amount, int newCash)
{
if (amount >= 100)
{
Console.WriteLine($"[Kill Tracker] Big score! +${amount}");
}
}

public void OnWeaponEquipped(string weapon)
{
Console.WriteLine($"[Kill Tracker] Armed with {weapon}. Stay dangerous!");
}

public void OnArmorEquipped(string armor)
{
Console.WriteLine($"[Kill Tracker] {armor} equipped. Better protection!");
}

public void OnGangJoined(string gangName)
{
Console.WriteLine($"[Kill Tracker] Welcome to {gangName}! Your crew awaits.");
}

public void OnBankHeistStart()
{
Console.WriteLine("[Kill Tracker] BANK HEIST INITIATED! High risk, high reward!");
}

public void OnGameSaved()
{
Console.WriteLine($"[Kill Tracker] Progress saved. Session stats - Kills: {sessionKills}, Damage: {totalDamageTaken}");
}

public void OnGameLoaded()
{
sessionKills = 0;
totalDamageTaken = 0;
Console.WriteLine("[Kill Tracker] Game loaded. Session stats reset.");
}

public void RegisterCustomContent()
{
}
}