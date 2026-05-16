using System;
using System.Net;
using System.Collections;

namespace CalcEngine
{
    class Tallyd
    {
        DateTime _sum, _sum2, _min = new DateTime(1900,1,1), _max = new DateTime(2999,12,31);
        private double _cnt;
        bool _numbersOnly;

        public Tallyd(bool numbersOnly)
        {
            _numbersOnly = numbersOnly;
        }
        public Tallyd()
        {
        }

        public void Add(Expression e)
        {
            // handle enumerables
            var ienum = e as IEnumerable;
            if (ienum != null)
            {
                foreach (var value in ienum)
                {
                    AddValue(value);
                }
                return;
            }

            // handle expressions
            AddValue(e.Evaluate());
        }
        void AddValue(object value)
        {
            // conversions
            if (!_numbersOnly)
            {
                // arguments that contain text evaluate as 0 (zero). 
                // empty text ("") evaluates as 0 (zero).
                if (value == null || value is string)
                {
                    value = 0;
                }
                // arguments that contain TRUE evaluate as 1; 
                // arguments that contain FALSE evaluate as 0 (zero).
                if (value is bool)
                {
                    value = (bool)value ? 1 : 0;
                }
            }

            // ints to doubles
            if (value is int)
            {
                value = (double)(int)value;
            }

            // tally
            if (value is DateTime)
            {
                var dbl = Convert.ToDateTime(value);
                //_sum += dbl;
                //_sum2 += dbl * dbl;
                _cnt++;
                if (_cnt == 1 || dbl < _min)
                {
                    _min = dbl;
                }
                if (_cnt == 1 || dbl > _max)
                {
                    _max = dbl;
                }
            }
        }
        //public double Count() { return _cnt; }
        //public double Sum() { return _sum; }
        //public double Average() { return _sum / _cnt; }
        public DateTime Min() { return _min; }
        public DateTime Max() { return _max; }
        //public double Range() { return _max - _min; }
        //public double VarP()
        //{
        //    var avg = Average();
        //    return _cnt <= 1 ? 0 : _sum2 / _cnt - avg * avg;
        //}
        //public double StdP()
        //{
        //    var avg = Average();
        //    return _cnt <= 1 ? 0 : Math.Sqrt(_sum2 / _cnt - avg * avg);
        //}
        //public double Var()
        //{
        //    var avg = Average();
        //    return _cnt <= 1 ? 0 : (_sum2 / _cnt - avg * avg) * _cnt / (_cnt - 1);
        //}
        //public double Std()
        //{
        //    var avg = Average();
        //    return _cnt <= 1 ? 0 : Math.Sqrt((_sum2 / _cnt - avg * avg) * _cnt / (_cnt - 1));
        //}
    }
}
