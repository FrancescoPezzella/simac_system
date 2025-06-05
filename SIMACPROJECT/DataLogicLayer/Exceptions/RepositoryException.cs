namespace DataAccessLayer.Exceptions
{
    public class RepositoryException : Exception
    {
        public bool IsRecoverable { get; init; }

        public RepositoryException(string message, bool isRecoverable = false)
            : base(message)
        {
            IsRecoverable = isRecoverable;
        }

        public RepositoryException(string message, Exception inner, bool isRecoverable = false)
            : base(message, inner)
        {
            IsRecoverable = isRecoverable;
        }
    }
}
