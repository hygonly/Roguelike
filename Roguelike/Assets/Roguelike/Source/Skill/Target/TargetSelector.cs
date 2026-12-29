
public class TargetSelector
{
    private TargetPolicyRuntimeData mData;

    public class Builder
    {
        TargetSelector mSelector = new TargetSelector();

        public Builder SetRuntimeData(in TargetPolicyRuntimeData _data)
        {
            mSelector.mData = _data;
            return this;
        }

        public TargetSelector Build()
        {
            return mSelector;
        }
    }
}
