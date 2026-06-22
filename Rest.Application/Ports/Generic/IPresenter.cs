namespace Rest.Application.Ports.Generic
{
    public interface IPresenter<FormatDataType>
    {
        public FormatDataType Content { get; }
    }
}
