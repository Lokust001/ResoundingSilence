/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: interface for objects that handle their own navigation.
* To Do:   N/A
*/

using UnityEngine;

public interface INavigationHandler
{
    bool HandleNavigation(Vector2 dir);
}
