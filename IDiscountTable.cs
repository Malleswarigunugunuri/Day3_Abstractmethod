using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_3_AbstractClassesInAction
{
    internal interface IDiscountTable
    {
        //using this interafce we can implement discount table for products
        //so that we can have different discount strategies for different products

        double CalculateDiscount(double price);
        //These methods are by default public and abstract that means they are
        //customized by the implementing class



    }