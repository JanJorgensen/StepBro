using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StepBro.Core.Data
{
    public static class ListUtils
    {
        /// <summary>
        /// Synchronizes an existing list with a source list, keeping existing elements that equals a source element.
        /// </summary>
        /// <typeparam name="T">List element type.</typeparam>
        /// <param name="list">The list to synchronize.</param>
        /// <param name="source">The source list to synchronize against.</param>
        /// <param name="keepTheOrder">Whether to keep the order of the current entries in the list.</param>
        /// <param name="actionOnNewEntries">An action to perform on entries not already found in the existing list.</param>
        /// <returns>Whether the list is changed.</returns>
        public static bool Synchronize<T>(
            this ObservableCollection<T> list,
            IEnumerable<T> source,
            bool keepTheOrder = false,
            Action<T> actionOnNewEntries = null) where T : class, IEquatable<T>
        {
            var listChanged = false;
            if (keepTheOrder)
            {
                var sourceList = source.ToList();

                for (int i = 0; i < list.Count;)
                {
                    var sourceIndex = sourceList.IndexOf(list[i]);
                    if (sourceIndex >= 0)
                    {
                        sourceList.RemoveAt(sourceIndex);
                        i++;
                    }
                    else
                    {
                        listChanged = true;
                        list.RemoveAt(i);
                    }
                }
                if (sourceList.Count > 0)
                {
                    listChanged = true;
                    // Append new entries.
                    foreach (var item in sourceList)
                    {
                        list.Append(item);
                    }
                }
            }
            else
            {
                int i = 0;
                foreach (var sourceEntry in source)
                {
                    var found = false;
                    for (int j = i; j < list.Count; j++)
                    {
                        if (list[j].Equals(sourceEntry))
                        {
                            if (j == i)
                            {
                                found = true;   // Let it be.
                                break;
                            }
                            else
                            {
                                list.Move(j, i);    // Move the entry forward.
                                found = true;
                                listChanged = true;
                                break;
                            }
                        }
                    }
                    if (!found)
                    {
                        listChanged = true;
                        if (actionOnNewEntries != null)
                        {
                            actionOnNewEntries(sourceEntry);
                        }
                        list.Insert(i, sourceEntry);
                    }
                    i++;
                }
                while (list.Count > i)
                {
                    listChanged = true;
                    list.RemoveAt(i);
                }
            }

            return listChanged;
        }


        public class FilteredCollection<TData> : ObservableCollection<TData> where TData : class, IEquatable<TData>
        {
            private ObservableCollection<TData> m_source;
            private List<TData> m_known = new List<TData>();
            private Predicate<TData> m_predicate;
            bool m_keepTheOrder;
            private Predicate<string> m_itemPropertyChangeCheck;

            public FilteredCollection(ObservableCollection<TData> source, Predicate<TData> predicate, bool keepTheOrder = false, Predicate<string> itemPropertyCheck = null)
            {
                m_source = source;
                m_predicate = predicate;

                m_source.CollectionChanged += Source_CollectionChanged;
                m_itemPropertyChangeCheck = (typeof(TData).IsAssignableTo(typeof(INotifyPropertyChanged))) ? itemPropertyCheck : null;
                if (m_itemPropertyChangeCheck != null) 
                {
                    this.AddItems(m_source);
                }

                m_keepTheOrder = keepTheOrder;
                this.ApplyFilter();
            }

            private void Source_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
            {
                switch (e.Action)
                {
                    case System.Collections.Specialized.NotifyCollectionChangedAction.Add:
                        if (m_itemPropertyChangeCheck != null)
                        {
                            this.AddItems(e.NewItems);
                            m_known.Clear();
                        }
                        break;
                    case System.Collections.Specialized.NotifyCollectionChangedAction.Remove:
                        if (m_itemPropertyChangeCheck != null)
                        {
                            this.RemoveItems(e.OldItems);
                            m_known.Clear();
                        }
                        break;
                    case System.Collections.Specialized.NotifyCollectionChangedAction.Replace:
                        if (m_itemPropertyChangeCheck != null)
                        {
                            this.RemoveItems(e.OldItems);
                            this.AddItems(e.NewItems);
                            m_known.Clear();
                        }
                        break;
                    case System.Collections.Specialized.NotifyCollectionChangedAction.Move:
                        break;
                    case System.Collections.Specialized.NotifyCollectionChangedAction.Reset:
                        if (m_itemPropertyChangeCheck != null)
                        {
                            foreach (var item in m_known)
                            {
                                (item as INotifyPropertyChanged).PropertyChanged += OnPropertyChanged; ;
                            }
                            m_known.Clear();
                        }
                        break;
                    default:
                        break;
                }
                this.ApplyFilter();
            }

            private void AddItems(System.Collections.IList items)
            {
                if (m_itemPropertyChangeCheck != null)
                {
                    foreach (var item in items)
                    {
                        m_known.Add(item as TData);
                        (item as INotifyPropertyChanged).PropertyChanged += OnPropertyChanged; ;
                    }
                }
            }
            private void RemoveItems(System.Collections.IList items)
            {
                if (m_itemPropertyChangeCheck != null)
                {
                    foreach (var item in items)
                    {
                        m_known.Add(item as TData);
                        (item as INotifyPropertyChanged).PropertyChanged += OnPropertyChanged; ;
                    }
                }
            }

            private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
            {
                if (m_itemPropertyChangeCheck(e.PropertyName)) ApplyFilter();
            }

            public void ApplyFilter()
            {
                this.Synchronize<TData>(m_source, m_keepTheOrder);
            }
        }
    }
}
