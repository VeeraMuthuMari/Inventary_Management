export interface MenuItem {
  id: number
  title: string
  icon?: string
  route?: string
  permission?: string
  active: boolean
  order: number
  children?: MenuItem[]
}
