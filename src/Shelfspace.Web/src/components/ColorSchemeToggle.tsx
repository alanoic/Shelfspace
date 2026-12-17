import { ActionIcon, Menu, useMantineColorScheme, type MantineColorScheme } from '@mantine/core';
import { IconCircleHalf2, IconMoonStars, IconSun } from '@tabler/icons-react';

const options: { value: MantineColorScheme; label: string; icon: typeof IconSun }[] = [
	{ value: 'light', label: 'Light', icon: IconSun },
	{ value: 'dark', label: 'Dark', icon: IconMoonStars },
	{ value: 'auto', label: 'Match system', icon: IconCircleHalf2 },
];

/** Light, dark or following the system; Mantine remembers the choice in localStorage. */
export function ColorSchemeToggle() {
	const { colorScheme, setColorScheme } = useMantineColorScheme();
	const current = options.find((option) => option.value === colorScheme) ?? options[2];
	const CurrentIcon = current.icon;

	return (
		<Menu position="bottom-end" width={170}>
			<Menu.Target>
				<ActionIcon variant="default" size="lg" aria-label={`Theme: ${current.label}`}>
					<CurrentIcon size={18} />
				</ActionIcon>
			</Menu.Target>
			<Menu.Dropdown>
				{options.map(({ value, label, icon: Icon }) => (
					<Menu.Item
						key={value}
						leftSection={<Icon size={16} />}
						onClick={() => setColorScheme(value)}
						fw={value === colorScheme ? 600 : undefined}
						aria-checked={value === colorScheme}
						role="menuitemradio"
					>
						{label}
					</Menu.Item>
				))}
			</Menu.Dropdown>
		</Menu>
	);
}
