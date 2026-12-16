using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunShootAngle : GunShootLimit
{
    public int amountPerShoot = 4;

    public int Angle = 15;

    public override void Shoot()
    {
        int mult = 0;

        for (int i = 0; i < amountPerShoot; i++)
        {
            if(i % 2 == 0)
            {
                mult++;
            }

            var projectile = Instantiate(prefabProjectile, positionToShoot);

            projectile.transform.localPosition = Vector3.zero;
            projectile.transform.localEulerAngles = Vector3.zero + Vector3.up * (i%2 == 0 ? Angle : -Angle) * mult;

            projectile.speed = Speed;
            projectile.transform.parent = null;
        }
    }
}
