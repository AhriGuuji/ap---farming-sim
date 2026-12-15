using UnityEngine;

    public struct Supply 
    {
        public float ResourceCapacity { get; private set; }
        public float CurrentResource { get; private set; }

        public Supply(float ResourceCapacity, float CurrentResource)
        {
            this.ResourceCapacity = ResourceCapacity;
            this.CurrentResource = CurrentResource;
        }

        public bool CanSpend(float value)
        {
            if (CurrentResource <= 0)
                return false;
            
            return true;
        }

        public void SpendResource(float value)
        {
            CurrentResource -= value;
            if (CurrentResource < 0)
                CurrentResource = 0;
        }

        public void RestoreResource(float value)
        {
            CurrentResource += value;
            if (CurrentResource > ResourceCapacity)
                CurrentResource = ResourceCapacity;
        }
    }
