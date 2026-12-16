using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunShootLimit : GunBase
{
    public float ShootLimit = 5f;

    public float ShootCooldown = 1.5f;

    public List<UIGunUpdater> uIGunUpdaters;
    private void Awake()
    {
        GetAllUIs();
    }
    private bool _Reloading = false;

    private float _currentShoots;

    protected override IEnumerator ShootCoroutine()
    {
        if(_Reloading)
            yield break;
        
      while (true)
        {
            if (_currentShoots < ShootLimit)
            {
                Shoot();
                _currentShoots++;
                CheckRecharge();
                UpdateUI();
                yield return new WaitForSeconds(timeBetweenShoot);
            }  
        }
    }
    private void CheckRecharge()
    {
        if(_currentShoots >= ShootLimit)
        {
            StopShoot();
            StartRecharging();
        }

    }
    private void StartRecharging()
    {
        _Reloading = true;
        StartCoroutine(RechargeCoroutine());
    }

    IEnumerator RechargeCoroutine()
    {
        float time = 0;
        while(time < ShootCooldown)
        {
            time += Time.deltaTime;
            uIGunUpdaters.ForEach(i => i.UpdateValue(time/ShootCooldown));
            yield return new WaitForEndOfFrame();
        }
        _currentShoots = 0;
        _Reloading = false;
    }

    private void UpdateUI()
    {
        uIGunUpdaters.ForEach(i => i.UpdateValue(ShootLimit, _currentShoots));
    }

    private void GetAllUIs()
    {
        uIGunUpdaters = GameObject.FindObjectsOfType<UIGunUpdater>().ToList();
    }
}
