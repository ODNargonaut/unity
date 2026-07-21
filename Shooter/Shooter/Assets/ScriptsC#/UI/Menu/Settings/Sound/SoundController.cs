using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*

    Данный компонент отвечает за воспроизведение звуков в игре
 
*/
public class SoundController : MonoBehaviour
{
    [SerializeField] private AudioSource soundSourcePlayer3D;
    [SerializeField] private AudioSource soundSource2D;
    [SerializeField] private AudioSource soundSourceMusic2D;

    /* Игрок */
    [SerializeField] private AudioClip step;
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip playerDamage;
    [SerializeField] private AudioClip hitReward;


    /* Оружие */
    [SerializeField] private AudioClip whenChoosingNums;

        /* Gun */
        [SerializeField] private AudioClip shotGun;
        [SerializeField] private AudioClip rechargeGun;
        [SerializeField] private AudioClip bullerNoneGun;
        [SerializeField] private AudioClip aimGun;

        /* AK47 */
        [SerializeField] private AudioClip shotAK47;
        [SerializeField] private AudioClip rechargeAK47;
        [SerializeField] private AudioClip bullerNoneAK47;
        [SerializeField] private AudioClip aimAK47;

        /* SniperRifle */
        [SerializeField] private AudioClip shotSniperRifle;
        [SerializeField] private AudioClip rechargeSniperRifle;
        [SerializeField] private AudioClip bullerNoneSniperRifle;
        [SerializeField] private AudioClip aimSniperRifle;

    /* Предметы */
    [SerializeField] private AudioClip whenChoosingClick;

        /* Исцеление */
        [SerializeField] private AudioClip itemHealth;

        /* Восстановить броню */
        [SerializeField] private AudioClip itemProtection;

        /* Больше нет */
        [SerializeField] private AudioClip itemsNone;

    /* Сюрприз */
    [SerializeField] private AudioClip surpriseDamage;
    [SerializeField] private AudioClip destruction;
    [SerializeField] private AudioClip negativeSur;
    [SerializeField] private AudioClip gift;

    /* Запасной выход */
    [SerializeField] private AudioClip reserveExit;

    /* Pюкзак-магазин */
    [SerializeField] private AudioClip openOrClose;
    [SerializeField] private AudioClip hover;
    [SerializeField] private AudioClip clickBuy;
    [SerializeField] private AudioClip notAvailable;
    [SerializeField] private AudioClip chapter;
    [SerializeField] private AudioClip improve;

    /* Волна */
    [SerializeField] private AudioClip waveNext;
    [SerializeField] private AudioClip waveEnd;

    /* Таймер */
    [SerializeField] private AudioClip tiktak;

    /* Меню/подменю */
    [SerializeField] private AudioClip hoverMenu;
    [SerializeField] private AudioClip saveGame;

    /* Регулировка звука */
    [SerializeField] private AudioClip clickSound;

    /* Сброс данных */
    [SerializeField] private AudioClip resetDt;

    /* Конец игры */
    [SerializeField] private AudioClip gameOver;

    private static bool activeSoundPlayer = false;
    private static string action = "";
    private static int id = -1;
    public static bool stopMusic = false;


    // 
    private void Start()
    {
        ActvSound("bkMPlay");
    }

    // 
    private void Update()
    {
        if (activeSoundPlayer)
        {
            SoundPlay();
            activeSoundPlayer = false;
        }

        if (stopMusic) SoundBkMStop();
    }

    // 
    public static void ActvSound(string actn, int ID=-1)
    {
        activeSoundPlayer = true;
        action = actn;
        id = ID;
    }

    // 
    private void SoundPlay()
    {        
        switch (action)
        {
            case "jump":         SoundJump();         break;
            case "playerDamage": SoundPlayerDamage(); break;
            case "hitReward":    SoundHitReward();    break;
            case "whenChoosingN": SoundWhenChoosingN(); break;
            case "shot":         SoundShot();         break;
            case "recharge":     SoundRecharge();     break;
            case "bulletNone":   SoundBulletsNone();  break;
            case "aim":          SoundAim();          break;
            case "whenChoosingClck": SoundWhenChoosingClck(); break;
            case "heal":         SoundHealth();       break;
            case "protection":   SoundProtection();   break;
            case "itemNone":     SoundItemsNone();    break;
            case "surpriseDamage": SoundSurpriseDamage(); break;
            case "destr":        SoundDestruction();  break;
            case "negative":     SoundNegative();     break;
            case "gift":         SoundGift();         break;
            case "exit":         SoundExit();         break;
            case "opn/cls":      SoundOpenOrClose();  break;
            case "hover":        SoundHover();        break;
            case "buy":          SoundBuy();          break;
            case "notAvailable": SoundNotAvailable(); break;
            case "chapter":      SoundChapter();      break;
            case "improve":      SoundImprove();      break;
            case "waveNext":     SoundWaveNext();     break;
            case "waveEnd":      SoundWaveEnd();      break;
            case "tiktak":       SoundTikTak();       break;
            case "hoverM":       SoundHoverMenu();    break;
            case "bkMPlay":      SoundBkMPlay();      break;
            case "saveGame":     SoundSaveGame();     break;
            case "clickSound":   SoundClickS();       break;
            case "reset":        SoundReset();        break;
            case "gameOver":     SoundGameOver();     break;
        }
    }

    /* ===== Игрок ===== */

    // 
    private void SoundJump() { soundSourcePlayer3D.PlayOneShot(jump); }

    // 
    private void SoundPlayerDamage() { soundSourcePlayer3D.PlayOneShot(playerDamage); }

    // 
    private void SoundHitReward() { soundSourcePlayer3D.PlayOneShot(hitReward); }

    /* ========== */


    /* Оружие */
    
    // 
    private void SoundWhenChoosingN() { soundSourcePlayer3D.PlayOneShot(whenChoosingNums); }

    // 
    private void SoundShot()
    {
        if (id == Gun.id) soundSourcePlayer3D.PlayOneShot(shotGun);
        if (id == AK47.id) soundSourcePlayer3D.PlayOneShot(shotAK47);
        if (id == SniperRifle.id) soundSourcePlayer3D.PlayOneShot(shotSniperRifle);
    }

    // 
    private void SoundRecharge()
    {
        if (id == Gun.id) soundSourcePlayer3D.PlayOneShot(rechargeGun);
        if (id == AK47.id) soundSourcePlayer3D.PlayOneShot(rechargeAK47);
        if (id == SniperRifle.id) soundSourcePlayer3D.PlayOneShot(rechargeSniperRifle);
    }

    // 
    private void SoundBulletsNone()
    {
        if (id == Gun.id) soundSourcePlayer3D.PlayOneShot(bullerNoneGun);
        if (id == AK47.id) soundSourcePlayer3D.PlayOneShot(bullerNoneGun);
        if (id == SniperRifle.id) soundSourcePlayer3D.PlayOneShot(bullerNoneGun);
    }

    // 
    private void SoundAim()
    {
        if (id == Gun.id) soundSourcePlayer3D.PlayOneShot(aimGun);
        if (id == AK47.id) soundSourcePlayer3D.PlayOneShot(aimAK47);
        if (id == SniperRifle.id) soundSourcePlayer3D.PlayOneShot(aimSniperRifle);
    }

    /* ========== */


    /* Предметы */

    // 
    private void SoundWhenChoosingClck() { soundSourcePlayer3D.PlayOneShot(whenChoosingClick); }

    // 
    private void SoundHealth() { soundSourcePlayer3D.PlayOneShot(itemHealth); }

    // 
    private void SoundProtection() { soundSourcePlayer3D.PlayOneShot(itemProtection); }

    // 
    private void SoundItemsNone() { soundSourcePlayer3D.PlayOneShot(itemsNone); }

    /* ========== */


    /* Зомби */

    // В раздумье
    // private void SoundZombieDamage() { soundSourcePlayer.PlayOneShot(zombieDamage); }

    /* ========== */


    /* Сюрприз */

    // 
    private void SoundSurpriseDamage() { soundSourcePlayer3D.PlayOneShot(surpriseDamage); }

    // 
    private void SoundDestruction() { soundSourcePlayer3D.PlayOneShot(destruction); }

    // 
    private void SoundNegative() { soundSourcePlayer3D.PlayOneShot(negativeSur); }

    // 
    private void SoundGift() { soundSourcePlayer3D.PlayOneShot(gift); }

    /* ========== */


    /* Запасной выход */

    // 
    private void SoundExit() { soundSourcePlayer3D.PlayOneShot(reserveExit); }

    /* ========== */


    /* Рюкзак-магазин */

    // 
    private void SoundOpenOrClose() { soundSourcePlayer3D.PlayOneShot(openOrClose); }

    // 
    private void SoundHover() { soundSourcePlayer3D.PlayOneShot(hover); }

    // 
    private void SoundBuy() { soundSourcePlayer3D.PlayOneShot(clickBuy); }

    // 
    private void SoundNotAvailable() { soundSourcePlayer3D.PlayOneShot(notAvailable); }

    // 
    private void SoundChapter() { soundSourcePlayer3D.PlayOneShot(chapter); }

    // 
    private void SoundImprove() { soundSourcePlayer3D.PlayOneShot(improve); }

    /* ========== */

    
    /* Волна */

    // 
    private void SoundWaveNext() { soundSource2D.PlayOneShot(waveNext); }

    // 
    private void SoundWaveEnd() { soundSource2D.PlayOneShot(waveEnd); }

    /* ========== */

    
    /* Таймер */

    // 
    private void SoundTikTak() { soundSourcePlayer3D.PlayOneShot(tiktak); }

    /* ========== */


    /* Меню/подменю */

    // 
    private void SoundHoverMenu() { soundSourcePlayer3D.PlayOneShot(hoverMenu); }

    // 
    private void SoundBkMPlay()
    {
        soundSourceMusic2D.clip = (Resources.Load("Music/bk_01") as AudioClip);
        soundSourceMusic2D.volume = 0.3f;
        soundSourceMusic2D.Play();
    }

    // 
    private void SoundBkMStop()
    {
        StartCoroutine(StopM());
    }

    private IEnumerator StopM()
    {
        yield return new WaitForSeconds(1.0f);
        soundSourceMusic2D.Stop();
        stopMusic = false;
    }

    // 
    private void SoundSaveGame() { soundSource2D.volume = 0.3f; soundSource2D.PlayOneShot(saveGame); }

    /* ========== */


    /* Регулировка звука */

    // 
    private void SoundClickS() { soundSource2D.PlayOneShot(clickSound); }

    /* ========== */

    /* Сброс данных */

    private void SoundReset() { soundSource2D.volume = 0.2f; soundSource2D.PlayOneShot(resetDt); }

    /* ========== */


    /* Конец игры */

    // 
    private void SoundGameOver() { soundSource2D.PlayOneShot(gameOver); }

    /* ========== */
}
