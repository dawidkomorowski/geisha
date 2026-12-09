namespace Geisha.Engine.Windowing;

/// <summary>
///     Specifies how the cursor's position is constrained relative to the game window.
/// </summary>
public enum CursorLockMode
{
    /// <summary>
    ///     Allows the cursor to move freely, including outside the game window.
    /// </summary>
    None,

    /// <summary>
    ///     Keeps the cursor at the center of the game window.
    /// </summary>
    Locked,

    /// <summary>
    ///     Confines the cursor to the bounds of the game window.
    /// </summary>
    Confined
}