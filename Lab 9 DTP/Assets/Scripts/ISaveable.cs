public interface ISaveable
{
    // Returns a serializable object representing the state to save
    object CaptureState();

    // Restores the state from a saved object
    void RestoreState(object state);
}
