// This code contains 3D SYSTEMS Confidential Information and is disclosed to you
// under a form of 3D SYSTEMS software license agreement provided separately to you.
//
// Notice
// 3D SYSTEMS and its licensors retain all intellectual property and
// proprietary rights in and to this software and related documentation and
// any modifications thereto. Any use, reproduction, disclosure, or
// distribution of this software and related documentation without an express
// license agreement from 3D SYSTEMS is strictly prohibited.
//
// ALL 3D SYSTEMS DESIGN SPECIFICATIONS, CODE ARE PROVIDED "AS IS.". 3D SYSTEMS MAKES
// NO WARRANTIES, EXPRESSED, IMPLIED, STATUTORY, OR OTHERWISE WITH RESPECT TO
// THE MATERIALS, AND EXPRESSLY DISCLAIMS ALL IMPLIED WARRANTIES OF NONINFRINGEMENT,
// MERCHANTABILITY, AND FITNESS FOR A PARTICULAR PURPOSE.
//
// Information and code furnished is believed to be accurate and reliable.
// However, 3D SYSTEMS assumes no responsibility for the consequences of use of such
// information or for any infringement of patents or other rights of third parties that may
// result from its use. No license is granted by implication or otherwise under any patent
// or patent rights of 3D SYSTEMS. Details are subject to change without notice.
// This code supersedes and replaces all information previously supplied.
// 3D SYSTEMS products are not authorized for use as critical
// components in life support devices or systems without express written approval of
// 3D SYSTEMS.
//
// Copyright (c) 2021 3D SYSTEMS. All rights reserved.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class GhostHaptic : MonoBehaviour
{
   public HapticPlugin HPlugin = null;

   public GameObject joint0;
   public GameObject joint1;
   public GameObject joint2;
   public GameObject joint3;
   public GameObject joint4;
   public GameObject joint5;

   public bool ShowGizmo = true;
   public bool ShowLabels = true;

    private void Update()
    {

        if (HPlugin == null)
            return;
    }

    float CalcAngle(float startPos, float endPos)
    {
        float result = 0;

        if(startPos < 0 && endPos < 0)
        {
            result = Mathf.Abs(endPos - startPos);
        }else if(startPos < 0 && endPos > 0)
        {
            result = endPos + Mathf.Abs(startPos);
        }
        else
        {
            result = Mathf.Abs(endPos - startPos);
        }

        return result;
    }

}



